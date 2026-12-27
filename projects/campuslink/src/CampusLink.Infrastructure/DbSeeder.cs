using CampusLink.Application;
using CampusLink.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusLink.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var db = provider.GetRequiredService<AppDbContext>();

        if (!db.Database.GetMigrations().Any())
            throw new InvalidOperationException(
                "No migrations found. Run Add-Migration InitialCreate first (see README).");

        await db.Database.MigrateAsync();

        var roles = provider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in AppRoles.All)
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        if ((await users.GetUsersInRoleAsync(AppRoles.Admin)).Count > 0)
            return;

        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "Set Seed:AdminEmail and Seed:AdminPassword in user secrets (see README).");

        var errors = await provider.GetRequiredService<IUserService>()
            .CreateAsync(new NewUser("System Administrator", email, password, AppRoles.Admin));
        if (errors.Count > 0)
            throw new InvalidOperationException(string.Join(" ", errors));
    }
}
