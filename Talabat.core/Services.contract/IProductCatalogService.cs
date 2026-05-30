using Talabat.core.Entites;
using Talabat.core.Shared.Pagination;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.ProductSpecs;

namespace Talabat.core.Services.contract
{
    public interface IProductCatalogService : IServiceMarker
    {
        Task<Result<PagedResult<Product>>> GetProductsAsync(ProductParamsSpec queryParams, CancellationToken cancellationToken = default);

        Task<Result<Product>> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<ProductBrand>>> GetBrandsAsync(CancellationToken cancellationToken = default);

        Task<Result<IReadOnlyList<ProductCategory>>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    }
}