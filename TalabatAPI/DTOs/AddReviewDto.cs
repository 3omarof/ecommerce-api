using FluentValidation;

namespace TalabatAPI.DTOs
{
    public class AddReviewDto
    {
        public Guid ProductId { get; set; }
        public int Rating { get; set; }
        public string Content { get; set; } = string.Empty;
    }

    public class AddReviewDtoValidator : AbstractValidator<AddReviewDto>
    {
        public AddReviewDtoValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("A valid product ID is required.");

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Review content is required.")
                .MinimumLength(10).WithMessage("Review content must be at least 10 characters.")
                .MaximumLength(2000).WithMessage("Review content cannot exceed 2000 characters.");
        }
    }
}


