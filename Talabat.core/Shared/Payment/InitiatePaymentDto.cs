using Core.Shared.Payment.FawaterkRequest;

namespace Core.Shared.Payment
{
    public class InitiatePaymentDto
    {
        public int PaymentMethodId { get; set; }
        public EInvoiceRedirectionUrls? RedirectionUrls { get; set; }
    }
}