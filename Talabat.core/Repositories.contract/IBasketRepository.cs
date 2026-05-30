using Talabat.core.Entites;

namespace Talabat.core.Repositories.contract
{
    public interface IBasketRepository
    {
        Task<Basket?> GetBasketAsync(Guid basketId);

        Task<Basket?> UpdateBasketAsync(Basket basket);

        Task<bool> DeleteBasketAsync(Guid basketId);
    }
}