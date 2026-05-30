using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.core.Entites.Identity
{
    public class AppUser : IdentityUser
    {
        public string DisplayName { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginOnUtc { get; set; }

        public Address? Address { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<AccessToken> AccessTokens { get; set; } = new List<AccessToken>();
        public ICollection<Chat.Message> SentMessages { get; set; } = new List<Chat.Message>();
        public ICollection<Chat.Message> ReceivedMessages { get; set; } = new List<Chat.Message>();

      
        public (bool IsValid, string ErrorMessage) ValidateAndAddAccessToken(AccessToken token)
        {
            if (token == null)
                return (false, "Access token cannot be null");

            if (string.IsNullOrWhiteSpace(token.Token))
                return (false, "Token value cannot be empty");

            if (token.ExpiresOnUtc <= DateTime.UtcNow)
                return (false, "Token expiration time must be in the future");

            if (token.AppUserId != this.Id)
                return (false, "Token does not belong to this user");

            if (AccessTokens.Any(t => t.Token == token.Token))
                return (false, "Token already exists in the collection");

            AccessTokens.Add(token);
            return (true, string.Empty);
        }

        public IEnumerable<AccessToken> GetValidAccessTokens()
        {
            return AccessTokens.Where(t => t.IsValid).ToList();
        }

        
        public IEnumerable<AccessToken> GetActiveAccessTokens()
        {
            return AccessTokens.Where(t => t.IsActive).ToList();
        }

        public void RevokeAllAccessTokens(string? reason = null)
        {
            foreach (var token in AccessTokens.Where(t => !t.IsRevoked))
            {
                token.Revoke(reason ?? "User revoked all tokens");
            }
        }

       
        public AccessToken? FindAndValidateAccessToken(string tokenValue)
        {
            var token = AccessTokens.FirstOrDefault(t => t.Token == tokenValue);
            if (token == null)
                return null;

            var (isValid, _) = token.ValidateToken();
            return isValid ? token : null;
        }

       
        public void CleanupExpiredTokens()
        {
            var expiredTokens = AccessTokens.Where(t => t.IsExpired || t.IsRevoked).ToList();
            foreach (var token in expiredTokens)
            {
                AccessTokens.Remove(token);
            }
        }
    }
}
