using FluentValidation;

namespace TalabatAPI.DTOs
{
    public class RevokeTokenRequestDto
    {
        public Guid userId { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
    }

    public class RevokeTokenRequestDtoValidator : AbstractValidator<RevokeTokenRequestDto>
    {
        public RevokeTokenRequestDtoValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty().WithMessage("Refresh token is required.");
        }
    }
}