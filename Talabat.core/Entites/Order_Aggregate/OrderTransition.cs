namespace Talabat.core.Entites.Order_Aggregate
{
    public class OrderTransition : BaseEntity
    {
        public OrderTransition()
        { }

        public OrderTransition(OrderStatus fromStatus, OrderStatus toStatus, string performedBy, string? note = null)
        {
            FromStatus = fromStatus;
            ToStatus = toStatus;
            PerformedBy = performedBy;
            Note = note;
            OccurredAt = DateTimeOffset.UtcNow;
        }

        public Guid OrderId { get; set; }
        public OrderStatus FromStatus { get; set; }
        public OrderStatus ToStatus { get; set; }
        public string PerformedBy { get; set; } = string.Empty;
        public string? Note { get; set; }
        public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

        public Order Order { get; set; } = null!;
    }
}
