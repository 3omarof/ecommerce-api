using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Entites;
using Talabat.core.Services.contract;
using Talabat.core.Specifications.ProductSpecs;
using TalabatAPI.DTOs;
using TalabatAPI.Errors;
using TalabatAPI.Helpers;

namespace TalabatAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ApiControllerBase
    {
        private readonly IProductCatalogService _catalogService;
        private readonly IMapper _mapper;

        public ProductsController(IProductCatalogService catalogService, IMapper mapper)
        {
            _catalogService = catalogService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<Pagination<ProductDto>>> GetAllProducts([FromQuery] ProductParamsSpec productParams)
        {
            var result = await _catalogService.GetProductsAsync(productParams);
            if (result.IsFailure) return HandleFailure(result.Error);

            var data = _mapper.Map<IReadOnlyList<ProductDto>>(result.Value.Data);
            return Ok(new Pagination<ProductDto>(
                new PaginationParams<ProductDto>(result.Value.PageIndex, result.Value.PageSize, result.Value.Count, data)
            ));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(Guid id)
        {
            var result = await _catalogService.GetProductByIdAsync(id);
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(_mapper.Map<ProductDto>(result.Value));
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetBrands()
        {
            var result = await _catalogService.GetBrandsAsync();
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(result.Value);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IReadOnlyList<ProductCategory>>> GetCategories()
        {
            var result = await _catalogService.GetCategoriesAsync();
            if (result.IsFailure) return HandleFailure(result.Error);
            return Ok(result.Value);
        }
    }
}