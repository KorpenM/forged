
using System.ComponentModel.DataAnnotations;
using Forged.Models.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Forged.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/account/register", Register)
            .AllowAnonymous();

        endpoints.MapPost("/account/login", Login)
            .AllowAnonymous();

        endpoints.MapPost("/account/logout", Logout)
            .RequireAuthorization();

        return endpoints;
    }

    private static async Task<IResult> Register(
        [FromForm] string? name,
        [FromForm] string? email,
        [FromForm] string? password,
        [FromForm] string? confirmPassword,
        UserManager<ApplicationUser> userManager)
    {
        name = name?.Trim();
        email = email?.Trim();

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(confirmPassword))
        {
            return Results.Redirect("/register?error=required");
        }

        if (name.Length > 100)
            return Results.Redirect("/register?error=name");

        if (email.Length > 256 ||
            !new EmailAddressAttribute().IsValid(email))
        {
            return Results.Redirect("/register?error=email");
        }

        if (password.Length < 10)
            return Results.Redirect("/register?error=password");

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
            var passwordError = result.Errors.Any(e =>
                e.Code.StartsWith("Password", StringComparison.OrdinalIgnoreCase));

            return Results.Redirect(
                passwordError
                    ? "/register?error=password"
                    : "/register?error=validation");
        }

        return Results.Redirect("/login?registered=true");
    }

    private static async Task<IResult> Login(
        [FromForm] string? email,
        [FromForm] string? password,
        SignInManager<ApplicationUser> signInManager)
    {
        email = email?.Trim();

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return Results.Redirect("/login?error=invalid");
        }

        var user = await signInManager.UserManager.FindByEmailAsync(email);

        if (user == null)
            return Results.Redirect("/login?error=invalid");

        var result = await signInManager.PasswordSignInAsync(
            user.UserName!,
            password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (result.Succeeded)
            return Results.Redirect("/");

        if (result.IsLockedOut)
            return Results.Redirect("/login?error=locked");

        if (result.IsNotAllowed)
            return Results.Redirect("/login?error=notallowed");

        return Results.Redirect("/login?error=invalid");
    }

    private static async Task<IResult> Logout(
        SignInManager<ApplicationUser> signInManager)
    {
        await signInManager.SignOutAsync();

        return Results.Redirect("/login?loggedout=true");
    }
}
