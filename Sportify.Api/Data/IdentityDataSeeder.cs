using Microsoft.AspNetCore.Identity;

namespace Sportify.Api.Data
{
    public static class IdentityDataSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
        {
            var roles = new[] { "admin", "user" };

            foreach (var role in roles)
            {
                var exists = await roleManager.RoleExistsAsync(role);
                if (!exists)
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }
}
