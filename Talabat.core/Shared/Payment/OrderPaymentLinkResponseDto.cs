using Talabat.core.Entites.Order_Aggregate;

namespace Core.Shared.Payment
{
    public class OrderPaymentLinkResponseDto
    {
        public Guid BookingId { get; set; }
        public OrderStatus Status { get; set; }
        public string PaymentUrl { get; set; }
    }
}