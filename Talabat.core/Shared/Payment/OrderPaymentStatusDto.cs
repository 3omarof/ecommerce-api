using Talabat.core.Entites.Order_Aggregate;

namespace Core.Shared.Payment;

public class OrderPaymentStatusDto
{
    public Guid OrderId { get; set; }

    public OrderStatus OrderStatus { get; set; }
    public string PaymentStatus { get; set; }
}