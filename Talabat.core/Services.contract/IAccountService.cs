using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IAccountService : IServiceMarker
    {
        Task<Result> RegisterAsync(string displayName, string email, string phoneNumber, string password);

        Task<Result<AccountAuthResultDto>> LoginAsync(string email, string password);

        Task<Result<AccountAuthResultDto>> RefreshTokenAsync(string refreshToken, Guid Id);

        Task<Result> RevokeRefreshTokenAsync(string refreshToken);

        Task<Result> SendEmailConfirmationAsync(string email);

        Task<Result> ConfirmEmailAsync(string email, string otp);

        Task<Result> ForgotPasswordAsync(string email, string resetPasswordBaseUrl);

        Task<Result> ResetPasswordAsync(string email, string token, string newPassword);
    }
}