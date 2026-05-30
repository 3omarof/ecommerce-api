using Microsoft.Extensions.Logging;
using Talabat.core.Entites;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.WishlistSpecs;

namespace Talabat.Services.Wishlist
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<core.Entites.Wishlist> _wishlistRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly ILogger<WishlistService> _logger;

        public WishlistService(
            IUnitOfWork unitOfWork,
            IGenericRepository<core.Entites.Wishlist> wishlistRepo,
            IGenericRepository<Product> productRepo,
            ILogger<WishlistService> logger)
        {
            _unitOfWork = unitOfWork;
            _wishlistRepo = wishlistRepo;
            _productRepo = productRepo;
            _logger = logger;
        }

        public async Task<Result<WishlistServiceResult>> GetWishlistAsync(string buyerEmail)
        {
            var spec = new WishlistWithItemsSpecification(buyerEmail);
            var wishlist = await _wishlistRepo.GetByIdWithSpecAsync(spec);

            if (wishlist == null)
            {
                wishlist = new core.Entites.Wishlist { BuyerEmail = buyerEmail };
                _wishlistRepo.Add(wishlist);
                await _unitOfWork.SaveChangesAsync();
            }

            return await BuildServiceResultAsync(wishlist);
        }

        public async Task<Result<WishlistServiceResult>> AddItemToWishlistAsync(string buyerEmail, Guid productId)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
                return Result<WishlistServiceResult>.Failure(new Error("Wishlist.ProductNotFound", "Product does not exist."));

            var spec = new WishlistWithItemsSpecification(buyerEmail);
            var wishlist = await _wishlistRepo.GetByIdWithSpecAsync(spec);

            if (wishlist == null)
            {
                wishlist = new core.Entites.Wishlist { BuyerEmail = buyerEmail };
                _wishlistRepo.Add(wishlist);
            }

            if (!wishlist.Items.Any(i => i.ProductId == productId))
            {
                wishlist.Items.Add(new WishlistItem { ProductId = productId, Wishlist = wishlist });
                _wishlistRepo.Update(wishlist);
                await _unitOfWork.SaveChangesAsync();
            }

            return await BuildServiceResultAsync(wishlist);
        }

        public async Task<Result<WishlistServiceResult>> RemoveItemFromWishlistAsync(string buyerEmail, Guid productId)
        {
            var spec = new WishlistWithItemsSpecification(buyerEmail);
            var wishlist = await _wishlistRepo.GetByIdWithSpecAsync(spec);

            if (wishlist == null)
                return Result<WishlistServiceResult>.Failure(new Error("Wishlist.NotFound", "Wishlist not found."));

            var item = wishlist.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                wishlist.Items.Remove(item);
                _wishlistRepo.Update(wishlist);
                await _unitOfWork.SaveChangesAsync();
            }

            return await BuildServiceResultAsync(wishlist);
        }

        private async Task<Result<WishlistServiceResult>> BuildServiceResultAsync(core.Entites.Wishlist wishlist)
        {
            var serviceResult = new WishlistServiceResult { BuyerEmail = wishlist.BuyerEmail };

            foreach (var item in wishlist.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null) continue;

                serviceResult.Items.Add(new WishlistItemServiceResult
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl,
                    CurrentPrice = product.Price,
                    IsAvailable = product.AvailableQuantity > 0
                });
            }

            return Result<WishlistServiceResult>.Success(serviceResult);
        }
    }
}