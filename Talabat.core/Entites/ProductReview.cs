using System;

namespace Talabat.core.Entites
{
    public class ProductReview : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public string UserEmail { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Content { get; set; } = string.Empty;
        public ReviewStatus Status { get; set; } = ReviewStatus.Approved;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}

