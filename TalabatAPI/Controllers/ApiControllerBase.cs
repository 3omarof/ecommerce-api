using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using Talabat.core.Shared.Results;
using TalabatAPI.Errors;

namespace TalabatAPI.Controllers
{
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected string CurrentUserEmail =>
            User.FindFirstValue(ClaimTypes.Email)
            ?? throw new UnauthorizedAccessException("Email claim missing.");

        protected Guid? GetUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                              ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                              ?? User.FindFirstValue("sub");

            if (string.IsNullOrWhiteSpace(userIdValue) || !Guid.TryParse(userIdValue, out var userId))
                return null;

            return userId;
        }

        protected string TraceId => HttpContext.TraceIdentifier;

        protected ActionResult Ok<T>(T data, string message = "Request succeeded.")
            => base.Ok(ApiResponse.Success(200, data, message));

        protected ActionResult Created<T>(string routeUri, T data, string message = "Resource created.")
            => base.Created(routeUri, ApiResponse.Success(201, data, message));

        protected ActionResult HandleFailure(Error error)
        {
            var (statusCode, defaultMessage) = error.Code switch
            {
                var c when c.EndsWith("NotFound") => (404, "Resource not found."),
                var c when c.EndsWith("Unauthorized") => (401, "Unauthorized."),
                var c when c.Contains("InvalidCredentials") => (401, "Invalid credentials."),
                var c when c.Contains("EmailNotConfirmed") => (401, "Email not confirmed."),
                var c when c.Contains("TokenExpired") => (401, "Token expired."),
                var c when c.Contains("Conflict") => (409, "Conflict."),
                _ => (400, "Bad request.")
            };

            var response = ApiResponse.Failure(statusCode, error.Message ?? defaultMessage, error.Code);

            return statusCode switch
            {
                401 => base.Unauthorized(response),
                404 => base.NotFound(response),
                409 => base.Conflict(response),
                _ => base.BadRequest(response)
            };
        }
    }
}