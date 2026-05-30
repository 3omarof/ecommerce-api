using Microsoft.Extensions.Logging;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Shared.Results;

namespace Talabat.Services.Payments
{
    public class PaymentWebhookReconciliationService
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PaymentWebhookReconciliationService> _logger;

        public PaymentWebhookReconciliationService(
            IGenericRepository<Order> orderRepository,
            IUnitOfWork unitOfWork,
            ILogger<PaymentWebhookReconciliationService> logger)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Result> ProcessPaymentConfirmationAsync(
            string invoiceId,
            string invoiceKey,
            decimal amountPaid,
            string? transactionReference = null)
        {
            if (string.IsNullOrWhiteSpace(invoiceId))
                return Result.Failure(new Error("Webhook.InvalidInvoiceId", "Invoice ID is required."));

            if (string.IsNullOrWhiteSpace(invoiceKey))
                return Result.Failure(new Error("Webhook.InvalidInvoiceKey", "Invoice key is required."));

            if (amountPaid <= 0)
                return Result.Failure(new Error("Webhook.InvalidAmount", "Amount paid must be greater than zero."));

            try
            {
                var orders = await _orderRepository.GetAllAsync();

                PaymentInvoice? matchingInvoice = null;
                Order? orderWithInvoice = null;

                foreach (var order in orders)
                {
                    var invoice = order.PaymentInvoices.FirstOrDefault(pi => pi.InvoiceId == invoiceId);
                    if (invoice != null)
                    {
                        matchingInvoice = invoice;
                        orderWithInvoice = order;
                        break;
                    }
                }

                if (matchingInvoice == null)
                {
                    _logger.LogWarning("Webhook received for unknown invoice: {InvoiceId}", invoiceId);
                    return Result.Failure(
                        new Error("Webhook.InvoiceNotFound",
                            $"No invoice found for ID: {invoiceId}"));
                }

                if (matchingInvoice.InvoiceKey != invoiceKey)
                {
                    _logger.LogError(
                        "Webhook security validation failed for invoice {InvoiceId}: Key mismatch",
                        invoiceId);
                    return Result.Failure(
                        new Error("Webhook.SecurityValidationFailed",
                            "Invoice key does not match. Potential security breach."));
                }

                if (matchingInvoice.Status == PaymentInvoiceStatus.Paid)
                {
                    _logger.LogWarning(
                        "Duplicate payment confirmation for invoice {InvoiceId}",
                        invoiceId);
                    return Result.Failure(
                        new Error("Webhook.DuplicatePayment",
                            "Invoice is already marked as paid."));
                }

                matchingInvoice.ConfirmPayment(
                    amountPaid: amountPaid,
                    transactionReference: transactionReference,
                    note: $"Payment confirmed via webhook at {DateTimeOffset.UtcNow:O}");

                _logger.LogInformation(
                    "PaymentInvoice marked as paid - OrderId: {OrderId}, InvoiceId: {InvoiceId}, Amount: {Amount}",
                    orderWithInvoice?.Id,
                    invoiceId,
                    amountPaid);

                if (orderWithInvoice != null)
                {
                    orderWithInvoice.PaymentStatus = PaymentStatus.Succeeded;
                    orderWithInvoice.PaymentCompletedAt = DateTimeOffset.UtcNow;
                    orderWithInvoice.AddTransition(
                        orderWithInvoice.Status,
                        OrderStatus.Confirmed,
                        "PaymentWebhook",
                        $"Payment confirmed for invoice {invoiceId}");

                    _orderRepository.Update(orderWithInvoice);
                }

                var saved = await _unitOfWork.SaveChangesAsync();
                if (saved <= 0)
                {
                    _logger.LogError(
                        "Failed to persist payment confirmation for invoice {InvoiceId}",
                        invoiceId);
                    return Result.Failure(
                        new Error("Webhook.PersistenceFailed",
                            "Failed to save payment confirmation."));
                }

                _logger.LogInformation(
                    "Successfully processed payment confirmation for invoice {InvoiceId}",
                    invoiceId);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment webhook for invoice {InvoiceId}", invoiceId);
                return Result.Failure(
                    new Error("Webhook.ProcessingError",
                        "An error occurred while processing the payment confirmation."));
            }
        }


        public async Task<Result> MarkInvoiceAsExpiredAsync(string invoiceId, string? reason = null)
        {
            if (string.IsNullOrWhiteSpace(invoiceId))
                return Result.Failure(new Error("Expiration.InvalidInvoiceId", "Invoice ID is required."));

            try
            {
                var orders = await _orderRepository.GetAllAsync();

                PaymentInvoice? matchingInvoice = null;
                Order? orderWithInvoice = null;

                foreach (var order in orders)
                {
                    var invoice = order.PaymentInvoices.FirstOrDefault(pi => pi.InvoiceId == invoiceId);
                    if (invoice != null)
                    {
                        matchingInvoice = invoice;
                        orderWithInvoice = order;
                        break;
                    }
                }

                if (matchingInvoice == null)
                {
                    _logger.LogWarning("Expiration request for unknown invoice: {InvoiceId}", invoiceId);
                    return Result.Failure(
                        new Error("Expiration.InvoiceNotFound",
                            $"No invoice found for ID: {invoiceId}"));
                }

                matchingInvoice.MarkAsExpired(reason);

                if (orderWithInvoice != null)
                {
                    orderWithInvoice.PaymentStatus = PaymentStatus.Failed;
                    orderWithInvoice.AddTransition(
                        orderWithInvoice.Status,
                        OrderStatus.PaymentFailed,
                        "PaymentExpiration",
                        $"Payment invoice expired: {reason}");

                    _orderRepository.Update(orderWithInvoice);
                }

                var saved = await _unitOfWork.SaveChangesAsync();
                if (saved <= 0)
                {
                    _logger.LogError(
                        "Failed to persist expiration for invoice {InvoiceId}",
                        invoiceId);
                    return Result.Failure(
                        new Error("Expiration.PersistenceFailed",
                            "Failed to save expiration status."));
                }

                _logger.LogInformation(
                    "Invoice marked as expired - InvoiceId: {InvoiceId}, OrderId: {OrderId}",
                    invoiceId,
                    orderWithInvoice?.Id);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking invoice as expired: {InvoiceId}", invoiceId);
                return Result.Failure(
                    new Error("Expiration.ProcessingError",
                        "An error occurred while marking invoice as expired."));
            }
        }
    }
}