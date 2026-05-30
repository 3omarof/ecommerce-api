using Talabat.core.Entites;

namespace Talabat.core.Specifications.ReviewSpecs
{
    public class ApprovedReviewsByProductSpecification : BaseSpecification<ProductReview>
    {
        public ApprovedReviewsByProductSpecification(Guid productId) 
            : base(r => r.ProductId == productId && r.Status == ReviewStatus.Approved)
        {
            AddOrderByDesc(r => r.CreatedAt);
        }
    }

    public class UserReviewByProductSpecification : BaseSpecification<ProductReview>
    {
        public UserReviewByProductSpecification(string userEmail, Guid productId) 
            : base(r => r.UserEmail == userEmail && r.ProductId == productId)
        {
        }
    }
}

