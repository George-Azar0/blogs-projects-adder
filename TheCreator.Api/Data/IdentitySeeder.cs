
using Microsoft.AspNetCore.Identity;
using TheCreator.Api.Models;

namespace TheCreator.Api.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        // Create the roles if they don't exist yet.
        string[] roles = ["Gast", "Editor", "Admin"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role {role}: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        // Create test users and assign their roles.
        await CreateUserAsync(
            userManager,
            configuration,
            "Gast",
            "IdentitySeed:Users:Gast");

        await CreateUserAsync(
            userManager,
            configuration,
            "Editor",
            "IdentitySeed:Users:Editor");

        await CreateUserAsync(
            userManager,
            configuration,
            "Admin",
            "IdentitySeed:Users:Admin");
    }

    private static async Task CreateUserAsync(
        UserManager<User> userManager,
        IConfiguration configuration,
        string role,
        string configurationKey)
    {
        var email = configuration[$"{configurationKey}:Email"];
        var password = configuration[$"{configurationKey}:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"Email or password is missing for the {role} test user.");
        }

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new User
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create {role} user: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var result = await userManager.AddToRoleAsync(user, role);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not assign {role} role: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
