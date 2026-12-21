using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookReviews.Web.Data;

public static class SeedData
{   
    public static async Task InitializeAsync(IServiceProvider services)
    {
        // Step 1. Migrate
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        // Step 2. Admin role, exists?
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(AppRoles.Admin));
        }

        // Step 3. Users role, exists? Create
        var config = services.GetRequiredService<IConfiguration>();
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            return;
        }

        // Step 4. Find the user by email; if not found, create it
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await EnsureUserAsync(userManager, email, password);

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
        {
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);
        }

        // Step 5. Normal users (no role)
        foreach (var user in config.GetSection("Seed:Users").GetChildren())
        {
            var userEmail = user["Email"];
            var userPassword = user["Password"];
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userPassword)) continue;

            await EnsureUserAsync(userManager, userEmail, userPassword);
        }
    }

    private static async Task<IdentityUser> EnsureUserAsync(UserManager<IdentityUser> userManager, string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email  = email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Could not create {email}: {errors}");
            }
        }
        return user;
    }
}