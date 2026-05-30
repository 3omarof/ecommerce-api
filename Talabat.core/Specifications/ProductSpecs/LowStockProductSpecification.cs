using Talabat.core.Entites;
using Talabat.core.Specifications;

namespace Talabat.core.Specifications.ProductSpecs
{
    public class LowStockProductSpecification : BaseSpecification<Product>
    {
        public LowStockProductSpecification()
            : base(p => p.AvailableQuantity <= p.LowStockThreshold)
        {
            AddOrderBy(p => p.AvailableQuantity);
        }
    }
}
