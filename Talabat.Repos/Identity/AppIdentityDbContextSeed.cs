using Microsoft.AspNetCore.Identity;
using Talabat.core.Entites.Identity;

namespace Talabat.Repos.Identity
{
    public static class AppIdentityDbContextSeed
    {
        public static async Task SeedUSersAsync(UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any())
            {
                var user = new AppUser
                {
                    DisplayName = "Omar Tamer",
                    Email = "omar@gmail.com",
                    UserName = "Omarof",
                    PhoneNumber = "01094835520",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Pa$$w0rd123!");


                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine(error.Description);
                    }
                }
                else
                {
                    await userManager.AddToRoleAsync(user, "Customer");
                    Console.WriteLine("Seed User Created ✔");
                }
            }
        }
    }
}