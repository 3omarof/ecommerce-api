using Core.Shared.Payment;
using Core.Shared.Payment.FawaterkRequest;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Settings;
using Talabat.core.Shared.Errors;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.OrderSpecs;

namespace Talabat.Services.Payments
{
    public class PaymentHandlerService : IPaymentHandlerService
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IPaymentService _paymentService;
        private readonly ITaxCalculator _taxCalculator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentHandlerService> _logger;
        private readonly FawaterakSettings _fawaterakSettings;

        public PaymentHandlerService(
            IGenericRepository<Order> orderRepository,
            IPaymentService paymentService,
            ITaxCalculator taxCalculator,
            IUnitOfWork unitOfWork,
            ILogger<PaymentHandlerService> logger,
            IOptions<FawaterakSettings> fawaterakSettings)
        {
            _orderRepository = orderRepository;
            _paymentService = paymentService;
            _taxCalculator = taxCalculator;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _fawaterakSettings = fawaterakSettings.Value;
        }

        public async Task<Result<EInvoiceResponseData>> InitiatePaymentAsync(
            Guid orderId,
            Guid userId,
            int paymentMethodId,
            EInvoiceRedirectionUrls? redirectionUrls = null)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(orderId, userId);
            var order = await _orderRepository.GetByIdWithSpecAsync(spec);

            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found for user {UserId}", orderId, userId);
                return Result<EInvoiceResponseData>.Failure(OrderErrors.OrderNotFound);
            }

            if (order.UserId != userId)
            {
                _logger.LogWarning("Unauthorized payment initiation attempt for order {OrderId} by user {UserId}", orderId, userId);
                return Result<EInvoiceResponseData>.Failure(new Error("Payment.Unauthorized", "You are not authorized to initiate payment for this order."));
            }

            if (order.PaymentType != PaymentType.Online)
            {
                _logger.LogWarning("Payment initiation failed - Order {OrderId} is not marked for online payment", orderId);
                return Result<EInvoiceResponseData>.Failure(new Error("Payment.InvalidType", "This order is not configured for online payment."));
            }

            if (order.PaymentStatus != PaymentStatus.Pending && order.PaymentStatus != PaymentStatus.Failed)
            {
                _logger.LogWarning("Payment initiation failed - Order {OrderId} payment status is {Status}", orderId, order.PaymentStatus);
                return Result<EInvoiceResponseData>.Failure(new Error("Payment.InvalidStatus", "Payment cannot be initiated for this order at its current status."));
            }

            var invoiceBuilder = new FawaterakInvoiceBuilder(_taxCalculator);
            var invoiceRequest = invoiceBuilder.BuildFromOrder(order, paymentMethodId, redirectionUrls);

            var validationResult = FawaterakInvoiceValidator.ValidateInvoice(invoiceRequest);
            if (validationResult.IsFailure)
            {
                _logger.LogError("Invoice validation failed: {Error}", validationResult.Error.Message);
                return Result<EInvoiceResponseData>.Failure(
                    new Error("Payment.InvalidInvoice", validationResult.Error.Message));
            }

            var invoiceResponse = await _paymentService.CreateEInvoiceAsync(invoiceRequest);
            if (invoiceResponse == null)
            {
                _logger.LogError("Failed to create invoice for order {OrderId}", orderId);
                return Result<EInvoiceResponseData>.Failure(new Error("Payment.InvoiceCreationFailed", "Failed to create payment invoice with the gateway."));
            }

            try
            {
                var paymentInvoice = order.CreatePaymentInvoice(
                    invoiceId: invoiceResponse.InvoiceId,
                    invoiceKey: invoiceResponse.InvoiceKey,
                    paymentUrl: invoiceResponse.Url,
                    providerKey: _fawaterakSettings.ProviderKey,
                    paymentMethodId: paymentMethodId,
                    paymentProviderName: "Fawaterak");

                _logger.LogInformation(
                    "Created PaymentInvoice entity - OrderId: {OrderId}, InvoiceId: {InvoiceId}, InvoiceKey: {InvoiceKey}",
                    orderId,
                    paymentInvoice.InvoiceId,
                    paymentInvoice.InvoiceKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create PaymentInvoice entity for order {OrderId}", orderId);
                return Result<EInvoiceResponseData>.Failure(
                    new Error("Payment.InvoiceStorageFailed", "Failed to store invoice data."));
            }

            order.PaymentReference = invoiceResponse.InvoiceId;
            order.PaymentStatus = PaymentStatus.Processing;
            order.AddTransition(order.Status, OrderStatus.Processing, "PaymentInitiation",
                $"Payment initiated with reference {invoiceResponse.InvoiceId}");
            var saved = 0;
            try
            {
                saved = await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError("DbUpdateConcurrencyException");
            }

            if (saved <= 0)
            {
                _logger.LogError("Failed to persist payment reference for order {OrderId}", orderId);
                return Result<EInvoiceResponseData>.Failure(new Error("Payment.PersistenceFailed", "Failed to save payment information."));
            }

            _logger.LogInformation("Payment initiated successfully for order {OrderId} with reference {Reference}", orderId, invoiceResponse.InvoiceId);

            return Result<EInvoiceResponseData>.Success(invoiceResponse);
        }
    }
}