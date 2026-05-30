using Microsoft.Extensions.Logging;
using Talabat.core.Entites;
using Talabat.core.Entites.Order_Aggregate;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Results;
using Talabat.core.Specifications.OrderSpecs;
using Talabat.core.Specifications.ReviewSpecs;

namespace Talabat.Services.Reviews
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<ProductReview> _reviewRepo;
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(
            IUnitOfWork unitOfWork,
            IGenericRepository<ProductReview> reviewRepo,
            IGenericRepository<Product> productRepo,
            IGenericRepository<Order> orderRepo,
            ILogger<ReviewService> logger)
        {
            _unitOfWork = unitOfWork;
            _reviewRepo = reviewRepo;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _logger = logger;
        }

        public async Task<Result<ReviewServiceResult>> AddReviewAsync(Guid userId, Guid productId, int rating, string content)
        {
            if (rating < 1 || rating > 5)
                return Result<ReviewServiceResult>.Failure(new Error("Review.InvalidRating", "Rating must be between 1 and 5."));

            if (string.IsNullOrWhiteSpace(content) || content.Length < 10)
                return Result<ReviewServiceResult>.Failure(new Error("Review.InvalidContent", "Review content must be at least 10 characters long."));

            var orderSpec = new OrderWithItemsAndDeliveryMethodSpecification(userId);
            var orders = await _orderRepo.GetAllWithSpecAsync(orderSpec);

            var PurchasedAndReceived = orders.FirstOrDefault(o =>
                (o.Status == OrderStatus.PaymentReceived || o.Status == OrderStatus.Delivered) &&
                o.Items.Any(i => i.ItemOrdered.ProductId == productId), null);

            if (PurchasedAndReceived == null)
                return Result<ReviewServiceResult>.Failure(new Error("Review.NotPurchased", "You can only review products you have purchased and received."));

            var duplicateSpec = new UserReviewByProductSpecification(PurchasedAndReceived.UserEmail, productId);
            var existingReview = await _reviewRepo.GetByIdWithSpecAsync(duplicateSpec);
            if (existingReview != null)
                return Result<ReviewServiceResult>.Failure(new Error("Review.AlreadyExists", "You have already submitted a review for this product."));

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var review = new ProductReview
                {
                    ProductId = productId,
                    UserEmail = PurchasedAndReceived.UserEmail,
                    Rating = rating,
                    Content = content,
                    Status = ReviewStatus.Approved,
                    CreatedAt = DateTimeOffset.UtcNow
                };

                _reviewRepo.Add(review);
                await RecalculateProductRatingAsync(productId, review, true);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return Result<ReviewServiceResult>.Success(MapToServiceResult(review));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Transaction failed during review addition for ProductId {ProductId}. Rolling back.", productId);
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        public async Task<Result<IReadOnlyList<ReviewServiceResult>>> GetApprovedReviewsAsync(Guid productId)
        {
            var spec = new ApprovedReviewsByProductSpecification(productId);
            var reviews = await _reviewRepo.GetAllWithSpecAsync(spec);
            return Result<IReadOnlyList<ReviewServiceResult>>.Success(reviews.Select(MapToServiceResult).ToList());
        }

        public async Task<Result<ReviewServiceResult>> ModerateReviewAsync(Guid reviewId, ReviewStatus newStatus)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var review = await _reviewRepo.GetByIdAsync(reviewId);
                if (review == null)
                    return Result<ReviewServiceResult>.Failure(new Error("Review.NotFound", "Review not found."));

                if (review.Status == newStatus)
                    return Result<ReviewServiceResult>.Success(MapToServiceResult(review));

                var wasApproved = review.Status == ReviewStatus.Approved;
                var isNowApproved = newStatus == ReviewStatus.Approved;

                review.Status = newStatus;
                _reviewRepo.Update(review);

                if (wasApproved != isNowApproved)
                    await RecalculateProductRatingAsync(review.ProductId, review, isNowApproved);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return Result<ReviewServiceResult>.Success(MapToServiceResult(review));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Transaction failed during review moderation for ReviewId {ReviewId}. Rolling back.", reviewId);
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        private async Task RecalculateProductRatingAsync(Guid productId, ProductReview changedReview, bool changedReviewIsNowApproved)
        {
            var approvedSpec = new ApprovedReviewsByProductSpecification(productId);
            var currentApproved = (await _reviewRepo.GetAllWithSpecAsync(approvedSpec)).ToList();

            if (!changedReviewIsNowApproved)
                currentApproved.RemoveAll(r => r.Id == changedReview.Id);
            else
                currentApproved.Add(changedReview);

            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null) return;

            product.ReviewCount = currentApproved.Count;
            product.AverageRating = currentApproved.Count > 0
                ? (decimal)currentApproved.Average(r => r.Rating)
                : 0;

            _productRepo.Update(product);
        }

        private static ReviewServiceResult MapToServiceResult(ProductReview review) => new()
        {
            ID = review.Id,
            ProductId = review.ProductId,
            UserEmail = review.UserEmail,
            Rating = review.Rating,
            Content = review.Content,
            Status = review.Status.ToString(),
            CreatedAt = review.CreatedAt
        };
    }
}