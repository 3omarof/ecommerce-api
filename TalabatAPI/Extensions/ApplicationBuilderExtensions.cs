using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Talabat.core.Entites.Identity;
using Talabat.Repos.Data;
using Talabat.Repos.Identity;
using TalabatAPI.Middlewares;

namespace TalabatAPI.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
            return app;
        }

        public static IApplicationBuilder UseJwtAuthenticationMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<JwtAuthenticationMiddleware>();
            return app;
        }

        public static async Task SeedDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var dbContext = services.GetRequiredService<StoreDbContext>();
            var identityDb = services.GetRequiredService<AppIdentityDbContext>();

            try
            {
                await dbContext.Database.MigrateAsync();
                await TalabatContextSeed.SeedAsync(dbContext);

                await identityDb.Database.MigrateAsync();

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                await EnsureRoleExists(roleManager, "Admin");
                await EnsureRoleExists(roleManager, "Customer");
                await EnsureRoleExists(roleManager, "Support");

                var userManager = services.GetRequiredService<UserManager<AppUser>>();
                await AppIdentityDbContextSeed.SeedUSersAsync(userManager);
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "A fatal error occurred during database migration or seeding.");
            }
        }

        private static async Task EnsureRoleExists(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}