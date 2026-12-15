using Microsoft.AspNetCore.Identity;
using TheCreator.Api.Dtos;
using TheCreator.Api.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;

namespace TheCreator.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        // Create a route group for authentication endpoints under the "/api/auth" path.
        //creates a user object with the provided email and password, adds the user to the "Gast" role, and returns a success message if registration is successful.
        var group = app.MapGroup("/api/auth");

        group.MapPost("/register", async (
            RegisterRequest request,
            UserManager<User> userManager) =>
        {
            var user = new User
            {
                UserName = request.Email,
                Email = request.Email
            };

            var result = await userManager.CreateAsync(
                user,
                request.Password);

            if (!result.Succeeded)
            {
                return Results.BadRequest(new
                {
                    errors = result.Errors.Select(error => error.Description)
                });
            }

            var roleResult = await userManager.AddToRoleAsync(
                user,
                "Gast");

            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(user);

                return Results.BadRequest(new
                {
                    errors = roleResult.Errors.Select(error => error.Description)
                });
            }

            return Results.Ok(new
            {
                message = "Registration successful."
            });
        }).AddEndpointFilter<AntiforgeryEndpointFilter>();


        group.MapPost("/login", async (
    LoginRequest request,
    UserManager<User> userManager,
    SignInManager<User> signInManager) =>
{
    var user = await userManager.FindByEmailAsync(request.Email);

    if (user is null)
    {
        return Results.Unauthorized();
    }

    var result = await signInManager.PasswordSignInAsync(
        user,
        request.Password,
        isPersistent: false,
        lockoutOnFailure: false);

    if (!result.Succeeded)
    {
        return Results.Json(new
        {
            succeeded = result.Succeeded,
            isLockedOut = result.IsLockedOut,
            isNotAllowed = result.IsNotAllowed,
            requiresTwoFactor = result.RequiresTwoFactor
        }, statusCode: 401);
    }

    return Results.Ok(new
    {
        message = "Login successful.",
        succeeded = result.Succeeded
    });
}).AddEndpointFilter<AntiforgeryEndpointFilter>();
        // Generate a CSRF token for the frontend.
        group.MapGet("/csrf", (
            HttpContext context,
            IAntiforgery antiforgery) =>
        {
            var tokens = antiforgery.GetAndStoreTokens(context);

            return Results.Ok(new
            {
                token = tokens.RequestToken
            });
        }).AllowAnonymous();
        // Get current user
        group.MapGet("/me", async (
            ClaimsPrincipal principal,
            UserManager<User> userManager) =>
        {
            var user = await userManager.GetUserAsync(principal);

            if (user is null)
            {
                return Results.Unauthorized();
            }

            var roles = await userManager.GetRolesAsync(user);

            return Results.Ok(new
            {
                email = user.Email,
                roles = roles
            });
        });

        group.MapPost("/logout", async (
                  SignInManager<User> signInManager) =>
              {
                  await signInManager.SignOutAsync();

                  return Results.Ok(new
                  {
                      message = "Logout successful."
                  });
              }).AddEndpointFilter<AntiforgeryEndpointFilter>()
                .RequireAuthorization();
    }
}
