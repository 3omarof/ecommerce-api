namespace Talabat.core.Entites.Identity
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresOnUtc { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? RevokedOnUtc { get; set; }
        public string? ReplacedByToken { get; set; }

        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; } = null!;

        public bool IsExpired => DateTime.UtcNow >= ExpiresOnUtc;
        public bool IsActive => RevokedOnUtc is null && !IsExpired;
    }
}


