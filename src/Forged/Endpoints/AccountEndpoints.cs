using Forged.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Forged.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/account/register", async (
            [FromForm] string name,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string confirmPassword,
            UserManager<ApplicationUser> userManager) =>
        {
            name = name?.Trim() ?? string.Empty;
            email = email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                return Results.Redirect("/register?error=required");
            }

            if (name.Length > 100)
                return Results.Redirect("/register?error=name");

            if (email.Length > 256)
                return Results.Redirect("/register?error=email");

            if (!string.Equals(
                    password,
                    confirmPassword,
                    StringComparison.Ordinal))
            {
                return Results.Redirect("/register?error=passwordmatch");
            }

            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null)
                return Results.Redirect("/register?error=emailtaken");

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Name = name,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                return Results.Redirect("/register?error=validation");
            }

            return Results.Redirect("/login?registered=true");
        });

        endpoints.MapPost("/account/login", async (
            [FromForm] string email,
            [FromForm] string password,
            SignInManager<ApplicationUser> signInManager) =>
        {
            email = email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return Results.Redirect("/login?error=invalid");
            }

            var result = await signInManager.PasswordSignInAsync(
                email,
                password,
                isPersistent: false,
                lockoutOnFailure: true);

            if (result.Succeeded)
                return Results.Redirect("/");

            if (result.IsLockedOut)
                return Results.Redirect("/login?error=locked");

            return Results.Redirect("/login?error=invalid");
        });

        endpoints.MapPost("/account/logout", async (
            SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Redirect("/login");
        });

        return endpoints;
    }
}