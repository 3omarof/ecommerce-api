using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Talabat.core.Services.contract;

namespace TalabatAPI.Controllers
{
    [Authorize]
    [ApiController()]
    [Route("api/Wishlist")]
    public class WishlistController : ApiControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _wishlistService.GetWishlistAsync(email!);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> AddToWishlist(Guid productId)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _wishlistService.AddItemToWishlistAsync(email!, productId);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveFromWishlist(Guid productId)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _wishlistService.RemoveItemFromWishlistAsync(email!, productId);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }
    }
}