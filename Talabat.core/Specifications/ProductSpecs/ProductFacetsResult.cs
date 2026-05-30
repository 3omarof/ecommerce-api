namespace Talabat.core.Specifications.ProductSpecs
{
    public class ProductFacetsResult
    {
        public IReadOnlyList<ProductFacetItem> Brands { get; set; } = [];
        public IReadOnlyList<ProductFacetItem> Categories { get; set; } = [];
    }
}