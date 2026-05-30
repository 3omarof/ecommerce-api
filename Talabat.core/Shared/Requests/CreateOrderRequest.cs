using core.Shared.Payment;
using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.core.Shared.Requests
{
    public class CreateOrderRequest
    {
        public Guid UserId { get; set; }
        public Guid BasketId { get; set; }
        public Guid DeliveryMethodId { get; set; }
        public Address ShippingAddress { get; set; } = null!;
        public PaymentType PaymentType { get; set; } = PaymentType.Cash;
        public PaymentMethod? PaymentMethodType { get; set; }
        public string? UserEmail { get; set; }
    }
}