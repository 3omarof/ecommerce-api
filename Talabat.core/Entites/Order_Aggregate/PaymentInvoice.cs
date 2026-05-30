namespace Talabat.core.Entites.Order_Aggregate
{
    public class PaymentInvoice : BaseEntity
    {
        public PaymentInvoice()
        { }

        public PaymentInvoice(
            string invoiceId,
            string invoiceKey,
            string paymentUrl,
            string providerKey,
            int paymentMethodId,
            Guid orderId,
            string paymentProviderName = "Fawaterak")
        {
            InvoiceId = invoiceId;
            InvoiceKey = invoiceKey;
            PaymentUrl = paymentUrl;
            ProviderKey = providerKey;
            PaymentMethodId = paymentMethodId;
            OrderId = orderId;
            PaymentProviderName = paymentProviderName;
            Status = PaymentInvoiceStatus.Pending;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public string InvoiceId { get; set; } = null!;
        public string InvoiceKey { get; set; } = null!;
        public string PaymentUrl { get; set; } = null!;
        public string ProviderKey { get; set; } = null!;
        public int PaymentMethodId { get; set; }
        public Guid OrderId { get; set; }
        public string PaymentProviderName { get; set; } = "Fawaterak";
        public PaymentInvoiceStatus Status { get; set; } = PaymentInvoiceStatus.Pending;
        public string? GatewayTransactionReference { get; set; }
        public decimal? AmountPaid { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? PaidAt { get; set; }
        public string? Notes { get; set; }

        public Order? Order { get; set; }

        public void ConfirmPayment(decimal amountPaid, string? transactionReference = null, string? note = null)
        {
            Status = PaymentInvoiceStatus.Paid;
            AmountPaid = amountPaid;
            GatewayTransactionReference = transactionReference;
            PaidAt = DateTimeOffset.UtcNow;
            if (!string.IsNullOrWhiteSpace(note))
                Notes = note;
        }

        public void MarkAsExpired(string? reason = null)
        {
            Status = PaymentInvoiceStatus.Expired;
            if (!string.IsNullOrWhiteSpace(reason))
                Notes = reason;
        }

        public void MarkAsFailed(string? reason = null)
        {
            Status = PaymentInvoiceStatus.Failed;
            if (!string.IsNullOrWhiteSpace(reason))
                Notes = reason;
        }

        public void Cancel(string? reason = null)
        {
            Status = PaymentInvoiceStatus.Cancelled;
            if (!string.IsNullOrWhiteSpace(reason))
                Notes = reason;
        }
    }
}