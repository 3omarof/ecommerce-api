using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Talabat.core.Entites;
using Talabat.core.Services.contract;
using TalabatAPI.DTOs;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [ApiController]
    [Route("api/Review")]
    public class ReviewsController : ApiControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetApprovedReviews(Guid productId)
        {
            var result = await _reviewService.GetApprovedReviewsAsync(productId);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddReview([FromBody] AddReviewDto dto)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized(ApiResponse.Failure(401, "User is not authenticated."));
            }
            var result = await _reviewService.AddReviewAsync(userId.Value, dto.ProductId, dto.Rating, dto.Content);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

        [HttpPatch("{reviewId}/moderate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ModerateReview(Guid reviewId, [FromQuery] ReviewStatus status)
        {
            var result = await _reviewService.ModerateReviewAsync(reviewId, status);
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }
    }
}