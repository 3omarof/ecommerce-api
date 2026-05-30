using Microsoft.Extensions.Caching.Distributed;
using Talabat.core.Entites;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Results;
using TalabatAPI.DTOs;

namespace Talabat.Services.Basket
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IDistributedCache _cache;

        private const string ProductCacheKeyPrefix = "product:";
        private const int CacheExpirationMinutes = 15;

        public BasketService(
            IBasketRepository basketRepository,
            IGenericRepository<Product> productRepository,
            IDistributedCache cache)
        {
            _basketRepository = basketRepository;
            _productRepository = productRepository;
            _cache = cache;
        }

        public async Task<Result<BasketDtoResponse>> GetBasketAsync(Guid basketId)
        {
            if (basketId == Guid.Empty)
                return Result<BasketDtoResponse>.Failure(new Error("Basket.InvalidId", "Basket ID is required."));

            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket is null)
                return Result<BasketDtoResponse>.Failure(BasketErrors.BasketNotFound);

            return Result<BasketDtoResponse>.Success(await MapBasketWithCachedProducts(basket));
        }

        public async Task<Result<BasketDtoResponse>> UpdateBasketAsync(UpdateBasket basketDto)
        {
            if (basketDto.Id == Guid.Empty || basketDto.Id == null)
                basketDto.Id = Guid.NewGuid();

            var existingBasket = await _basketRepository.GetBasketAsync((Guid)basketDto.Id);
            var basket = existingBasket ?? new Talabat.core.Entites.Basket { Id = (Guid)basketDto.Id };

            var mapResult = await MapToEntityAsync(basket, basketDto);
            if (mapResult.IsFailure)
                return Result<BasketDtoResponse>.Failure(mapResult.Error);

            var updatedOrCreated = await _basketRepository.UpdateBasketAsync(basket);
            if (updatedOrCreated is null)
                return Result<BasketDtoResponse>.Failure(new Error("Basket.UpdateFailed", "Failed to update basket."));

            return Result<BasketDtoResponse>.Success(await MapBasketWithCachedProducts(updatedOrCreated));
        }

        public async Task<Result> DeleteBasketAsync(Guid basketId)
        {
            await _basketRepository.DeleteBasketAsync(basketId);
            return Result.Success();
        }

        private async Task<BasketDtoResponse> MapBasketWithCachedProducts(Talabat.core.Entites.Basket basket)
        {
            var items = new List<BasketItemDto>();

            foreach (var item in basket.Items)
            {
                if (item is not null)
                {
                    items.Add(new BasketItemDto
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        ImageUrl = item.PictureUrl,
                        UnitPrice = item.Price,
                        Quantity = item.Quantity
                    });
                }
            }

            return new BasketDtoResponse
            {
                Id = basket.Id,
                Items = items.OrderBy(x => x.ProductName).ThenBy(x => x.ProductId).ToList()
            };
        }

        private async Task<Result> MapToEntityAsync(Talabat.core.Entites.Basket basket, UpdateBasket dto)
        {
            var productIds = dto.Items.Select(x => x.ProductId).Distinct().ToList();
            var products = await _productRepository.GetByIdsAsync(productIds);

            var productMap = products.ToDictionary(p => p.Id);

            var items = new List<BasketItem>();
            foreach (var dtoItem in dto.Items)
            {
                if (!productMap.TryGetValue(dtoItem.ProductId, out var product))
                    return Result.Failure(new Error("Basket.ProductNotFound", $"Product {dtoItem.ProductId} not found."));

                items.Add(new BasketItem
                {
                    ProductId = dtoItem.ProductId,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl,
                    Price = product.Price,
                    Quantity = dtoItem.Quantity,
                    BasketId = basket.Id.ToString(),
                    Basket = basket
                });
            }

            basket.Items = items;
            return Result.Success();
        }
    }
}