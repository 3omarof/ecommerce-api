using Core.Shared.Payment.FawaterkRequest;

namespace Core.Shared.Payment
{
    public class CreateOrderPaymentRequestDto
    {
        public Guid OrderId { get; set; }

        public int PaymentMethodId { get; set; }

        public EInvoiceRedirectionUrls? RedirectionUrls { get; set; }
    }
}