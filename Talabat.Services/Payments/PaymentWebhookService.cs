using Core.Shared.Payment;
using Microsoft.Extensions.Logging;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Errors;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.OrderSpecs;

namespace Talabat.Services.Payments
{
    public class PaymentWebhookService : IPaymentWebhookService
    {
        private readonly IPaymentService _paymentService;
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentWebhookService> _logger;

        public PaymentWebhookService(
            IPaymentService paymentService,
            IGenericRepository<Order> orderRepository,
            IUnitOfWork unitOfWork,
            ILogger<PaymentWebhookService> logger)
        {
            _paymentService = paymentService;
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Result> HandleSuccessWebhookAsync(WebHookModel webhook, CancellationToken cancellationToken = default)
        {
            if (webhook == null)
                return Result.Failure(PaymentErrors.InvalidPaymentMethod);

            if (!_paymentService.VerifyWebhook(webhook))
            {
                _logger.LogWarning("Invalid webhook signature for invoice {InvoiceId}", webhook.InvoiceId);
                return Result.Failure(PaymentErrors.InvalidWebhookSignature);
            }

            var spec = new OrderByInvoiceIdWithItemsAndDeliveryMethodSpecification(webhook.InvoiceId);
            var orders = await _orderRepository.GetAllWithSpecAsync(spec);
            var order = orders.FirstOrDefault();

            if (order == null)
            {
                _logger.LogWarning("Order not found for payment reference {Reference}", webhook.InvoiceId);
                return Result.Failure(OrderErrors.OrderNotFound);
            }

            if (order.PaymentStatus == PaymentStatus.Succeeded)
            {
                _logger.LogInformation("Payment already processed for order {OrderId}", order.Id);
                return Result.Success();
            }

            if (order.PaymentStatus != PaymentStatus.Processing && order.PaymentStatus != PaymentStatus.Pending)
            {
                _logger.LogWarning("Order {OrderId} not in valid payment status", order.Id);
                return Result.Failure(PaymentErrors.OrderNotPendingPayment);
            }

            if (Math.Abs(order.GetTotal() - webhook.PaidAmount) > 0.01m)
            {
                _logger.LogWarning("Payment amount mismatch for order {OrderId}. Expected: {Expected}, Received: {Received}",
                    order.Id, order.GetTotal(), webhook.PaidAmount);
                return Result.Failure(PaymentErrors.InsufficientPaymentAmount);
            }

            try
            {
                order.PaymentStatus = PaymentStatus.Succeeded;
                order.PaymentCompletedAt = DateTimeOffset.UtcNow;
                order.Status = OrderStatus.Confirmed;

                _orderRepository.Update(order);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Payment successfully processed for order {OrderId}", order.Id);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment success webhook for order {OrderId}", order.Id);
                return Result.Failure(PaymentErrors.WebhookProcessingFailed);
            }
        }

        public async Task<Result> HandleSuccessWebhookAsync(string invoiceReference, CancellationToken cancellationToken = default)
        {
            return Result.Success();
        }

        public async Task<Result> HandleFailedWebhookAsync(FaliledWebHook webhook, CancellationToken cancellationToken = default)
        {
            if (webhook == null)
                return Result.Failure(PaymentErrors.InvalidPaymentMethod);

            var orders = _orderRepository.GetQueryable().Where(o => o.PaymentReference == webhook.InvoiceId.ToString()).ToList();
            var order = orders.FirstOrDefault();

            if (order == null)
            {
                _logger.LogWarning("Order not found for failed payment reference {Reference}", webhook.InvoiceId);
                return Result.Failure(OrderErrors.OrderNotFound);
            }

            if (order.PaymentStatus == PaymentStatus.Failed)
            {
                _logger.LogInformation("Payment failure already processed for order {OrderId}", order.Id);
                return Result.Success();
            }

            try
            {
                order.PaymentStatus = PaymentStatus.Failed;
                order.Status = OrderStatus.PaymentFailed;

                _orderRepository.Update(order);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Payment failure processed for order {OrderId}", order.Id);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment failure webhook for order {OrderId}", order.Id);
                return Result.Failure(PaymentErrors.WebhookProcessingFailed);
            }
        }

        public async Task<Result> HandleCancelledWebhookAsync(CancelTransactionModel cancelTransaction, CancellationToken cancellationToken = default)
        {
            if (cancelTransaction == null)
                return Result.Failure(PaymentErrors.InvalidPaymentMethod);

            if (!_paymentService.VerifyCancelTransaction(cancelTransaction))
            {
                _logger.LogWarning("Invalid webhook signature for cancelled payment invoice {InvoiceId}", cancelTransaction.ReferenceId);
                return Result.Failure(PaymentErrors.InvalidWebhookSignature);
            }

            var orders = _orderRepository.GetQueryable().Where(o => o.PaymentReference == cancelTransaction.ReferenceId).ToList();
            var order = orders.FirstOrDefault();

            if (order == null)
            {
                _logger.LogWarning("Order not found for cancelled payment reference {Reference}", cancelTransaction.ReferenceId);
                return Result.Failure(OrderErrors.OrderNotFound);
            }

            if (order.PaymentStatus == PaymentStatus.Cancelled)
            {
                _logger.LogInformation("Payment cancellation already processed for order {OrderId}", order.Id);
                return Result.Success();
            }

            try
            {
                order.PaymentStatus = PaymentStatus.Cancelled;
                order.Status = OrderStatus.Cancelled;

                _orderRepository.Update(order);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Payment cancellation processed for order {OrderId}", order.Id);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment cancellation webhook for order {OrderId}", order.Id);
                return Result.Failure(PaymentErrors.WebhookProcessingFailed);
            }
        }
    }
}