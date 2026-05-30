using Talabat.core.Entites;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Pagination;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.ProductSpecs;

namespace Talabat.Services.Catalog
{
    public class ProductCatalogService : IProductCatalogService
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<ProductCategory> _categoryRepo;
        private readonly IGenericRepository<ProductBrand> _brandsRepo;

        public ProductCatalogService(
            IGenericRepository<Product> productRepo,
            IGenericRepository<ProductCategory> categoryRepo,
            IGenericRepository<ProductBrand> brandsRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _brandsRepo = brandsRepo;
        }

        public async Task<Result<Product>> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var spec = new ProductWithCAtegoryAndBrandSpecification(id);
            var product = await _productRepo.GetByIdWithSpecAsync(spec);

            if (product == null)
                return Result<Product>.Failure(new Error("Product.NotFound", "Product not found."));

            return Result<Product>.Success(product);
        }

        public async Task<Result<IReadOnlyList<ProductBrand>>> GetBrandsAsync(CancellationToken cancellationToken = default)
        {
            var brands = await _brandsRepo.GetAllAsync();
            return Result<IReadOnlyList<ProductBrand>>.Success(brands);
        }

        public async Task<Result<IReadOnlyList<ProductCategory>>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        {
            var categories = await _categoryRepo.GetAllAsync();
            return Result<IReadOnlyList<ProductCategory>>.Success(categories);
        }

        public async Task<Result<PagedResult<Product>>> GetProductsAsync(ProductParamsSpec queryParams, CancellationToken cancellationToken = default)
        {
            var spec = new ProductWithCAtegoryAndBrandSpecification(queryParams);
            var products = await _productRepo.GetAllWithSpecAsync(spec);
            var countSpec = new ProductWithCriteriaAndCountSpecification(queryParams);
            var totalCount = await _productRepo.CountAsync(countSpec);
            var pagedResult = new PagedResult<Product>(
                queryParams.PageIndex,
                queryParams.PageSize,
                totalCount,
                products);

            return Result<PagedResult<Product>>.Success(pagedResult);
        }
    }
}