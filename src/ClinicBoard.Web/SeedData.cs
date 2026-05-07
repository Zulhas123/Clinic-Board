using ClinicBoard.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace ClinicBoard.Web;

public static class SeedData
{
    public static async Task EnsureSeededAsync(RoleManager<ApplicationRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        const string adminRole = "Admin";

        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            await roleManager.CreateAsync(new ApplicationRole { Name = adminRole });
        }

        var adminEmail = "admin@clinicboard.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                Email = adminEmail,
                UserName = adminEmail,
                EmailConfirmed = true,
                DisplayName = "Admin"
            };
            await userManager.CreateAsync(adminUser, "Admin1234");
        }

        if (!await userManager.IsInRoleAsync(adminUser, adminRole))
        {
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }
    }
}

