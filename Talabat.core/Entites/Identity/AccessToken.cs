using System.ComponentModel.DataAnnotations;

namespace Talabat.core.Entites.Identity
{
    public class AccessToken : BaseEntity
    {
        public string Token { get; set; } = string.Empty;

        public DateTime ExpiresOnUtc { get; set; }

        public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;

        public DateTime? RevokedOnUtc
        {
            get; set;
        }

        public string? UserAgent { get; set; }

        public DateTime? LastUsedOnUtc { get; set; }

        public int UsageCount { get; set; } = 0;

        public string? RevocationReason { get; set; }

        [MaxLength(450)]
        public string AppUserId { get; set; } = string.Empty;

        public AppUser AppUser { get; set; } = null!;

        public bool IsExpired => DateTime.UtcNow >= ExpiresOnUtc;

        public bool IsRevoked => RevokedOnUtc.HasValue;

        public bool IsValid => !IsExpired && !IsRevoked;

        public bool IsActive => IsValid;

        public int? MinutesUntilExpiration
        {
            get
            {
                if (IsExpired)
                    return null;

                var remaining = ExpiresOnUtc - DateTime.UtcNow;
                return (int)remaining.TotalMinutes;
            }
        }

        public (bool IsValid, string ErrorMessage) ValidateToken(string? deviceIdentifier = null)
        {
            if (IsExpired)
                return (false, "Token has expired");

            if (IsRevoked)
                return (false, $"Token has been revoked: {RevocationReason ?? "no reason provided"}");

            if (string.IsNullOrWhiteSpace(Token))
                return (false, "Token value is empty");

            return (true, string.Empty);
        }

        public void Revoke(string? reason = null)
        {
            if (RevokedOnUtc.HasValue)
                throw new InvalidOperationException("Token is already revoked");

            RevokedOnUtc = DateTime.UtcNow;
            RevocationReason = reason ?? "Manually revoked";
        }

        public void RecordUsage()
        {
            if (!IsValid)
                throw new InvalidOperationException("Cannot record usage for invalid token");

            LastUsedOnUtc = DateTime.UtcNow;
            UsageCount++;
        }

        public bool ShouldRotate(int maxAgeInDays = 30)
        {
            if (IsExpired || IsRevoked)
                return false;

            var age = DateTime.UtcNow - CreatedOnUtc;
            return age.TotalDays > maxAgeInDays;
        }

        public bool IsSuspiciouslyInactive(int inactivityThresholdDays = 7)
        {
            if (!LastUsedOnUtc.HasValue)
            {
                var age = DateTime.UtcNow - CreatedOnUtc;
                return age.TotalDays > inactivityThresholdDays;
            }

            var inactivity = DateTime.UtcNow - LastUsedOnUtc.Value;
            return inactivity.TotalDays > inactivityThresholdDays;
        }
    }
}