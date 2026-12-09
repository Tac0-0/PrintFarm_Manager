using Data_PrintFarm_Manager.Entities;
using Microsoft.AspNetCore.Identity;

namespace Data_PrintFarm_Manager.Configurations;

public static class IdentitySeeder
{
    public static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles = { "Admin", "Operator", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                EnsureSucceeded(result);
            }
        }
    }

    public static async Task SeedAdminAsync(UserManager<User> userManager, string password)
    {
        var admin = await userManager.FindByNameAsync("admin");

        if (admin == null)
        {
            admin = new User
            {
                UserName = "admin",
                FirstName = "Admin",
                LastName = "Administrator"
            };

            var result = await userManager.CreateAsync(admin, password);
            EnsureSucceeded(result);
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var result = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(result);
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
