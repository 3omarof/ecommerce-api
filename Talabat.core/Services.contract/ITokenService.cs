using System.Security.Claims;
using Talabat.core.Entites.Identity;

namespace Talabat.core.Services.contract
{
    public interface ITokenService : IServiceMarker
    {
        Task<string> CreateTokenAsync(AppUser user);

        string GenerateRefreshToken();

        DateTime GetRefreshTokenExpiryDate();

        Task<ClaimsPrincipal?> IsAccessTokenValid(string accessToken);

        ClaimsPrincipal? GetPrincipalFromExpiredToken(string accessToken);
    }
}