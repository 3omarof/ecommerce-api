using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.core.Entites.Identity;

namespace Talabat.Repos.Data.Configurations
{
    public class AccessTokenConfiguration : IEntityTypeConfiguration<AccessToken>
    {
        public void Configure(EntityTypeBuilder<AccessToken> builder)
        {
            builder.HasKey(at => at.Id);

            builder.Property(at => at.Id)
                .IsRequired();

            builder.Property(at => at.Token)
                .IsRequired()
                .HasMaxLength(1024)
                .HasComment("JWT or similar access token");

            builder.Property(at => at.ExpiresOnUtc)
                .IsRequired()
                .HasComment("Token expiration date in UTC");

            builder.Property(at => at.CreatedOnUtc)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Token creation date in UTC");

            builder.Property(at => at.RevokedOnUtc)
                .HasComment("Token revocation date in UTC (null if not revoked)");

            builder.Property(at => at.UserAgent)
                .HasMaxLength(512)
                .HasComment("User agent string from token issuance");

            builder.Property(at => at.LastUsedOnUtc)
                .HasComment("Last time token was used");

            builder.Property(at => at.UsageCount)
                .IsRequired()
                .HasDefaultValue(0)
                .HasComment("Number of times token has been used");

            builder.Property(at => at.RevocationReason)
                .HasMaxLength(512)
                .HasComment("Reason for revocation (if any)");

            builder.Property(at => at.AppUserId)
                .IsRequired()
                .HasMaxLength(450)
                .HasComment("Reference to AppUser");

            builder.HasOne(at => at.AppUser)
                .WithMany(u => u.AccessTokens)
                .HasForeignKey(at => at.AppUserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            builder.HasIndex(at => at.AppUserId)
                .HasDatabaseName("IX_AccessToken_AppUserId")
                .IsUnique(false);

            builder.HasIndex(at => at.Token)
                .HasDatabaseName("IX_AccessToken_Token")
                .IsUnique(true);

            builder.HasIndex(at => at.ExpiresOnUtc)
                .HasDatabaseName("IX_AccessToken_ExpiresOnUtc")
                .IsUnique(false);

            builder.HasIndex(at => new { at.AppUserId, at.RevokedOnUtc, at.ExpiresOnUtc })
                .HasDatabaseName("IX_AccessToken_AppUserId_Status")
                .IsUnique(false);

            builder.ToTable("AccessTokens", t =>
            {
                t.HasComment("Access tokens issued to users for API authentication. " +
                    "Includes validation properties and lifecycle management.");
            });

            builder.Ignore(at => at.IsExpired);
            builder.Ignore(at => at.IsRevoked);
            builder.Ignore(at => at.IsValid);
            builder.Ignore(at => at.IsActive);
            builder.Ignore(at => at.MinutesUntilExpiration);
        }
    }
}