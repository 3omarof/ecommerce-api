using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.core.Specifications.OrderSpecs
{
    public class OrderWithItemsAndDeliveryMethodSpecification : BaseSpecification<Order>
    {
        public OrderWithItemsAndDeliveryMethodSpecification(Guid userId)
            : base(o => o.UserId == userId)
        {
            Includes.Add(o => o.DeliveryMethod);
            Includes.Add(o => o.Items);
            Includes.Add(o => o.Transitions);
            Includes.Add(o => o.ShippingAddress);
          

            AddOrderByDesc(o => o.OrderDate);
        }

        public OrderWithItemsAndDeliveryMethodSpecification(Guid orderId, Guid userId)
            : base(o => o.Id == orderId && o.UserId == userId)
        {
            Includes.Add(o => o.DeliveryMethod);
            Includes.Add(o => o.Items);
        }
    }
}