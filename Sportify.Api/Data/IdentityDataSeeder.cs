using Microsoft.AspNetCore.Identity;
using Sportify.Api.Identity;
using Sportify.Shared.Constants;

namespace Sportify.Api.Data
{
    public static class IdentityDataSeeder
    {
        public static async Task SeedRolesAndAdminAsync(
            RoleManager<IdentityRole<Guid>> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            var roles = new[] { RoleNames.Admin, RoleNames.Coach, RoleNames.Student };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }

            var adminEmail = "admin@sportify.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            var adminFirstName = "Admin";
            var adminLastName = "Sistemoğlu";
            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    PhoneNumber = "+900000000000",
                    FirstName = adminFirstName,
                    LastName = adminLastName
                };

                var result = await userManager.CreateAsync(user, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "admin");
            }
        }
    }

}
