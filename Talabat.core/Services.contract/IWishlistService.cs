using System.Threading.Tasks;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IWishlistService
    {
        Task<Result<WishlistServiceResult>> GetWishlistAsync(string buyerEmail);
        Task<Result<WishlistServiceResult>> AddItemToWishlistAsync(string buyerEmail, Guid productId);
        Task<Result<WishlistServiceResult>> RemoveItemFromWishlistAsync(string buyerEmail, Guid productId);
    }

    public class WishlistServiceResult
    {
        public string BuyerEmail { get; set; } = string.Empty;
        public System.Collections.Generic.List<WishlistItemServiceResult> Items { get; set; } = new();
    }

    public class WishlistItemServiceResult
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsAvailable { get; set; }
    }
}


