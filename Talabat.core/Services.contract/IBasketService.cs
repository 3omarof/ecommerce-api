using Talabat.core.Shared.Results;
using TalabatAPI.DTOs;

namespace Talabat.core.Services.contract
{
    public interface IBasketService
    {
        Task<Result<BasketDtoResponse>> GetBasketAsync(Guid basketId);

        Task<Result<BasketDtoResponse>> UpdateBasketAsync(UpdateBasket basket);

        Task<Result> DeleteBasketAsync(Guid basketId);
    }
}