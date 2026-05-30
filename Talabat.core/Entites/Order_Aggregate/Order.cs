namespace Talabat.core.Entites.Order_Aggregate
{
    public class Order : BaseEntity
    {
        public Order()
        { }

        public Order(Guid userId, Address shippingAddress, DeliveryMethod deliveryMethod,
            IReadOnlyList<OrderItem> items, decimal subtotal, PaymentType paymentType = PaymentType.Cash, string? userEmail = null)
        {
            UserId = userId;
            ShippingAddress = shippingAddress;
            DeliveryMethod = deliveryMethod;
            Items = items;
            Subtotal = subtotal;
            PaymentType = paymentType;
            UserEmail = userEmail ?? string.Empty;
            PaymentStatus = PaymentStatus.Pending;
        }

        public int? PaymentIntentId { get; set; }
        public Guid UserId { get; set; }
        public string UserEmail { get; set; }

        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public Address ShippingAddress { get; set; } = null!;
        public DeliveryMethod DeliveryMethod { get; set; } = null!;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public IReadOnlyList<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal Subtotal { get; set; }
        public PaymentType PaymentType { get; set; } = PaymentType.Cash;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string? PaymentReference { get; set; }
        public DateTimeOffset? PaymentCompletedAt { get; set; }

        private readonly List<OrderTransition> _transitions = new();
        public IReadOnlyList<OrderTransition> Transitions => _transitions.AsReadOnly();

        private readonly List<PaymentInvoice> _paymentInvoices = new();
        public IReadOnlyList<PaymentInvoice> PaymentInvoices => _paymentInvoices.AsReadOnly();

        public void AddTransition(OrderStatus from, OrderStatus to, string performedBy, string? note = null)
        {
            _transitions.Add(new OrderTransition(from, to, performedBy, note));
        }

        public PaymentInvoice CreatePaymentInvoice(
            string invoiceId,
            string invoiceKey,
            string paymentUrl,
            string providerKey,
            int paymentMethodId,
            string paymentProviderName = "Fawaterak")
        {
            var invoice = new PaymentInvoice(
                invoiceId: invoiceId,
                invoiceKey: invoiceKey,
                paymentUrl: paymentUrl,
                providerKey: providerKey,
                paymentMethodId: paymentMethodId,
                orderId: Id,
                paymentProviderName: paymentProviderName);

            _paymentInvoices.Add(invoice);
            return invoice;
        }

        public decimal GetTotal()
        {
            return Subtotal + DeliveryMethod.Cost;
        }
    }
}