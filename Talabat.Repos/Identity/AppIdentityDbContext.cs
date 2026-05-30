using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Talabat.core.Entites.Chat;
using Talabat.core.Entites.Identity;

namespace Talabat.Repos.Identity
{
    public class AppIdentityDbContext : IdentityDbContext<AppUser>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options) : base(options)
        {
        }

        public DbSet<AccessToken> AccessTokens { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(
                typeof(AppIdentityDbContext).Assembly,
                type => type.Namespace != null && (type.Namespace.Contains("Identity.Configurations") || type.Namespace.Contains("Data.Configurations.Chat"))
            );
        }
    }
}