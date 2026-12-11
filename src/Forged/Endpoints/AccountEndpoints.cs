
using Forged.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Forged.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        // Registration
        endpoints.MapPost("/account/register", async (
            [FromForm] string name,
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string confirmPassword,
            UserManager<ApplicationUser> userManager) =>
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return Results.BadRequest("All fields are required.");
            }

            if (password != confirmPassword)
            {
                return Results.BadRequest("Passwords do not match.");
            }

            var user = new ApplicationUser
            {
                UserName = email.Trim(),
                Email = email.Trim(),
                Name = name.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    " ",
                    result.Errors.Select(error => error.Description));

                return Results.BadRequest(errors);
            }

            return Results.Redirect("/login?registered=true");
        });

        // Login
        endpoints.MapPost("/account/login", async (
            [FromForm] string email,
            [FromForm] string password,
            SignInManager<ApplicationUser> signInManager) =>
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return Results.BadRequest("Email and password are required.");
            }

            var result = await signInManager.PasswordSignInAsync(
                email.Trim(),
                password,
                isPersistent: false,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return Results.Redirect("/login?error=invalid");
            }

            return Results.Redirect("/workouts");
        });

        return endpoints;
    }
}
