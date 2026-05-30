using Talabat.core.Entites;

namespace Talabat.core.Specifications.ProductSpecs
{
    public class ProductWithCAtegoryAndBrandSpecification : BaseSpecification<Product>
    {
        public ProductWithCAtegoryAndBrandSpecification(ProductParamsSpec productParams)
            : base
            (p =>
                 (string.IsNullOrEmpty(productParams.Search) || p.Name.ToLower().Contains(productParams.Search.ToLower()))
            &&
                 (!productParams.CategoryId.HasValue || p.CategoryId == productParams.CategoryId)
            &&
                 (!productParams.BrandId.HasValue || p.BrandId == productParams.BrandId)
            )
        {
            ApplyPagination((productParams.PageIndex - 1) * productParams.PageSize, productParams.PageSize);

            IncludeImplementation();

            if (!string.IsNullOrEmpty(productParams.Sort))
            {
                switch (productParams.Sort)
                {
                    case "priceAsc":
                        AddOrderBy(p => p.Price);
                        break;

                    case "priceDesc":
                        AddOrderByDesc(p => p.Price);
                        break;

                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
            else
                AddOrderBy(p => p.Name);
        }

        public ProductWithCAtegoryAndBrandSpecification(Guid id)
            : base(p => p.Id == id)
        {
            IncludeImplementation();
        }

        private void IncludeImplementation()
        {
            Includes.Add(p => p.ProductCategory);
            Includes.Add(p => p.ProductBrand);
        }
    }
}

