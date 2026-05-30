using Talabat.core.Entites;
using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IReviewService
    {
        Task<Result<ReviewServiceResult>> AddReviewAsync(Guid userId, Guid productId, int rating, string content);

        Task<Result<IReadOnlyList<ReviewServiceResult>>> GetApprovedReviewsAsync(Guid productId);

        Task<Result<ReviewServiceResult>> ModerateReviewAsync(Guid reviewId, ReviewStatus status);
    }

    public class ReviewServiceResult
    {
        public Guid ID { get; set; }
        public Guid ProductId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public System.DateTimeOffset CreatedAt { get; set; }
    }
}