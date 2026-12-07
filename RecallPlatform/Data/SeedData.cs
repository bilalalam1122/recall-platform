using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace RecallPlatform.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Employee", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Demo accounts for development and marking only.
        await EnsureUserAsync(services, "employee@andtr.test", "Employee", "Employee123!");
        await EnsureUserAsync(services, "customer@andtr.test", "Customer", "Customer123!");

        var env = services.GetRequiredService<IWebHostEnvironment>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatasetImporter");
        await DatasetImporter.ImportAsync(db, env.ContentRootPath, logger);
    }

    private static async Task EnsureUserAsync(IServiceProvider services, string email, string role, string password)
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Could not create seed user: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }
}
