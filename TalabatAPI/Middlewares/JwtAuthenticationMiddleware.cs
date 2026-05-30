using Talabat.core.Services.contract;

namespace TalabatAPI.Middlewares
{
    public class JwtAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public JwtAuthenticationMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context, ITokenService tokenService)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.Split(" ").Last();

            if (string.IsNullOrEmpty(token))
            {
                await _next(context);
                return;
            }

            var principal = await tokenService.IsAccessTokenValid(token);

            if (principal == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("{\"message\": \"Unauthorized: Invalid token or user does not exist.\"}");
                return;
            }
            context.User = principal;
            await _next(context);
        }
    }
}