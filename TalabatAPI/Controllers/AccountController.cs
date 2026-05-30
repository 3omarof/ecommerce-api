using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Talabat.core.Services.contract;
using TalabatAPI.DTOs;

namespace TalabatAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ApiControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto model)
        {
            var result = await _accountService.LoginAsync(model.Email, model.Password);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return Ok(new UserDto
            {
                DisplayName = result.Value.DisplayName,
                Email = result.Value.Email,
                accessToken = result.Value.AccessToken,
                RefreshToken = result.Value.RefreshToken
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var result = await _accountService.RegisterAsync(model.DisplayName, model.Email, model.PhoneNumber, model.Password);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return Ok(new { Success = true, Message = "Registration completed. Check your email for the OTP confirmation code." });
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken([FromBody] RevokeTokenRequestDto model)
        {
            var result = await _accountService.RefreshTokenAsync(model.RefreshToken, model.userId);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return Ok(new TokenResponseDto
            {
                AccessToken = result.Value.AccessToken,
                RefreshToken = result.Value.RefreshToken,
                RefreshTokenExpiresOnUtc = result.Value.RefreshTokenExpiresOnUtc
            });
        }

        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<IActionResult> RevokeToken([FromBody] RevokeTokenRequestDto model)
        {
            var result = await _accountService.RevokeRefreshTokenAsync(model.RefreshToken);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return NoContent();
        }

        [HttpPost("send-email-confirmation")]
        public async Task<IActionResult> SendEmailConfirmation([FromQuery] string email)
        {
            var result = await _accountService.SendEmailConfirmationAsync(email);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return Accepted(new { Success = true, Message = "OTP confirmation code sent to email." });
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailDto model)
        {
            var result = await _accountService.ConfirmEmailAsync(model.Email, model.Otp);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return Ok(new { Success = true, Message = "Email confirmed successfully." });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            var endpoint = $"{Request.Scheme}://{Request.Host}/api/account/reset-password";
            var result = await _accountService.ForgotPasswordAsync(model.Email, endpoint);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return Accepted();
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            var result = await _accountService.ResetPasswordAsync(model.Email, model.Token, model.NewPassword);
            if (result.IsFailure)
                return HandleFailure(result.Error);

            return NoContent();
        }
    }
}