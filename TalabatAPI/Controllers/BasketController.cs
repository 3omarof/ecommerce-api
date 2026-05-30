using Microsoft.AspNetCore.Mvc;
using Talabat.core.Services.contract;
using TalabatAPI.DTOs;

namespace TalabatAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ApiControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet]
        public async Task<ActionResult<BasketDtoResponse>> GetBasket(Guid id)
        {
            var result = await _basketService.GetBasketAsync(id);
            if (result.IsFailure) return HandleFailure(result.Error);

            var dto = new BasketDtoResponse
            {
                Id = result.Value.Id,
                Items = result.Value.Items.Select(i => new DTOs.BasketItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    ImageUrl = i.ImageUrl,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDtoResponse>> UpdateBasket(UpdateBasket basket)
        {
            var result = await _basketService.UpdateBasketAsync(basket);
            if (result.IsFailure) return HandleFailure(result.Error);

            var dto = new BasketDtoResponse
            {
                Id = result.Value.Id,

                Items = result.Value.Items.Select(i => new BasketItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    ImageUrl = i.ImageUrl,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            };
            return Ok(dto);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBasket(Guid id)
        {
            var result = await _basketService.DeleteBasketAsync(id);
            if (result.IsFailure) return HandleFailure(result.Error);
            return NoContent();
        }
    }
}