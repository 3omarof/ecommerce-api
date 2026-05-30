using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.core.Specifications.OrderSpecs
{
    public class OrderByInvoiceIdWithItemsAndDeliveryMethodSpecification : BaseSpecification<Order>
    {
        public OrderByInvoiceIdWithItemsAndDeliveryMethodSpecification(long invoiceId)
            : base(o => o.PaymentInvoices.Any(pi => pi.InvoiceId == invoiceId.ToString()))
        {
            Includes.Add(o => o.DeliveryMethod);
            Includes.Add(o => o.Items);
            Includes.Add(o => o.Transitions);
            Includes.Add(o => o.ShippingAddress);
            Includes.Add(o => o.PaymentInvoices);

            AddOrderByDesc(o => o.OrderDate);
        }
    }
}
