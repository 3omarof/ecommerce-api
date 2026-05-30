using Talabat.core.Shared.Results;

namespace Talabat.core.Services.contract
{
    public interface IEmailService : IServiceMarker
    {
        Task<Result> SendEmailConfirmationAsync(string email, string confirmationLink);
        Task<Result> SendEmailConfirmationOtpAsync(string email, string otp);
        Task<Result> SendPasswordResetAsync(string email, string resetLink);
    }
}
