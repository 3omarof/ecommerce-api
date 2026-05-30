using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text;
using Talabat.core.Entites.Identity;
using Talabat.core.Services.contract;
using Talabat.core.Shared.Results;

namespace Talabat.Services.Auth
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly JwtOptions _jwtOptions;

        public AccountService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService,
            IEmailService emailService,
            IOptions<JwtOptions> jwtOptions)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _emailService = emailService;
            _jwtOptions = jwtOptions.Value;
        }

        public async Task<Result> RegisterAsync(string displayName, string email, string phoneNumber, string password)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser is not null)
                return Result.Failure(IdentityErrors.EmailAlreadyExists);

            var user = new AppUser
            {
                DisplayName = displayName,
                Email = email,
                UserName = email.Split('@')[0],
                PhoneNumber = phoneNumber,
                EmailConfirmed = false
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
                return Result.Failure(MapIdentityErrors(createResult));

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");
            if (!roleResult.Succeeded)
                return Result.Failure(IdentityErrors.RoleAssignmentFailed);

            var otpResult = await SendEmailConfirmationAsync(email);
            if (otpResult.IsFailure)
                return otpResult;

            return Result.Success();
        }

        public async Task<Result<AccountAuthResultDto>> LoginAsync(string email, string password)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user is null)
                return Result<AccountAuthResultDto>.Failure(IdentityErrors.InvalidCredentials);
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

            if (!isPasswordValid)
                return Result<AccountAuthResultDto>.Failure(IdentityErrors.InvalidCredentials);

            if (!user.EmailConfirmed)
                return Result<AccountAuthResultDto>.Failure(IdentityErrors.EmailNotConfirmed);

            await RevokeAllRefreshTokensAsync(user);
            await _userManager.UpdateSecurityStampAsync(user);
            user.SecurityStamp = await _userManager.GetSecurityStampAsync(user);
            var accessToken = await CreateAndAttachAccessToken(user);

            var refreshToken = CreateAndAttachRefreshToken(user);
            await _userManager.UpdateAsync(user);

            return Result<AccountAuthResultDto>.Success(new AccountAuthResultDto
            {
                DisplayName = user.DisplayName,
                Email = user.Email!,
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresOnUtc = refreshToken.ExpiresOnUtc
            });
        }

        public async Task<Result<AccountAuthResultDto>> RefreshTokenAsync(string refreshToken, Guid userId)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId.ToString());

            if (user is null)
                return Result<AccountAuthResultDto>.Failure(IdentityErrors.UserNotFound);

            var existingRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken);

            if (existingRefreshToken is null || !existingRefreshToken.IsActive)
            {
                await RevokeAllRefreshTokensAsync(user);
                await _userManager.UpdateAsync(user);
                return Result<AccountAuthResultDto>.Failure(IdentityErrors.RefreshTokenInvalid);
            }

            existingRefreshToken.RevokedOnUtc = DateTime.UtcNow;

            var newRefreshToken = CreateAndAttachRefreshToken(user);
            var newAccessToken = await _tokenService.CreateTokenAsync(user);

            await _userManager.UpdateSecurityStampAsync(user);
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return Result<AccountAuthResultDto>.Failure(IdentityErrors.InvalidCredentials);

            return Result<AccountAuthResultDto>.Success(new AccountAuthResultDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token,
                RefreshTokenExpiresOnUtc = newRefreshToken.ExpiresOnUtc
            });
        }

        public async Task<Result> RevokeRefreshTokenAsync(string refreshToken)
        {
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken));

            if (user is null)
                return Result.Failure(IdentityErrors.RefreshTokenNotFound);

            var token = user.RefreshTokens.First(t => t.Token == refreshToken);
            if (!token.IsActive)
                return Result.Failure(IdentityErrors.RefreshTokenInvalid);

            token.RevokedOnUtc = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return Result.Success();
        }

        public async Task<Result> SendEmailConfirmationAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Failure(IdentityErrors.UserNotFound);

            var otp = EmailConfirmationOtpStore.CreateOrUpdate(email);
            return await _emailService.SendEmailConfirmationOtpAsync(email, otp);
        }

        public async Task<Result> ConfirmEmailAsync(string email, string otp)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Failure(IdentityErrors.UserNotFound);

            if (!EmailConfirmationOtpStore.Verify(email, otp))
                return Result.Failure(IdentityErrors.InvalidToken);

            user.EmailConfirmed = true;
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return Result.Failure(MapIdentityErrors(updateResult));

            return Result.Success();
        }

        public async Task<Result> ForgotPasswordAsync(string email, string resetPasswordBaseUrl)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Success();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(token));
            var link = $"{resetPasswordBaseUrl}?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(encodedToken)}";

            return await _emailService.SendPasswordResetAsync(email, link);
        }

        public async Task<Result> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Failure(IdentityErrors.UserNotFound);

            if (!TryDecodeToken(token, out var decodedToken))
                return Result.Failure(IdentityErrors.InvalidToken);

            var result = await _userManager.ResetPasswordAsync(user, decodedToken!, newPassword);

            if (!result.Succeeded)
                return Result.Failure(MapIdentityErrors(result));

            return Result.Success();
        }

        private RefreshToken CreateAndAttachRefreshToken(AppUser user)
        {
            var token = new RefreshToken
            {
                Token = _tokenService.GenerateRefreshToken(),
                CreatedOnUtc = DateTime.UtcNow,
                ExpiresOnUtc = _tokenService.GetRefreshTokenExpiryDate()
            };

            user.RefreshTokens.Add(token);
            return token;
        }

        private static Task RevokeAllRefreshTokensAsync(AppUser user)
        {
            var now = DateTime.UtcNow;
            foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
            {
                token.RevokedOnUtc = now;
            }

            return Task.CompletedTask;
        }

        private static bool TryDecodeToken(string token, out string? decodedToken)
        {
            decodedToken = null;

            try
            {
                var unescaped = Uri.UnescapeDataString(token);
                var bytes = Convert.FromBase64String(unescaped);
                decodedToken = Encoding.UTF8.GetString(bytes);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static Error MapIdentityErrors(IdentityResult result)
        {
            var first = result.Errors.FirstOrDefault();
            if (first is null)
                return IdentityErrors.OperationFailed;

            return new Error($"Identity.{first.Code}", first.Description);
        }

        private async Task<string> CreateAndAttachAccessToken(AppUser user)
        {
            var accessToken = new AccessToken
            {
                AppUser = user,
                AppUserId = user.Id,
                CreatedOnUtc = DateTime.UtcNow,
                ExpiresOnUtc = DateTime.UtcNow,

                Token = await _tokenService.CreateTokenAsync(user)
            };

            user.AccessTokens.Add(accessToken);
            return accessToken.Token;
        }
    }
}