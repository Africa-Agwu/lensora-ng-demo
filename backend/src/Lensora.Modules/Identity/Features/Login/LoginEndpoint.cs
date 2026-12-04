using System.Security.Claims;
using FluentValidation;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Domain;
using Lensora.Modules.Identity.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Identity.Features.Login;

public record LoginRequest(string Email, string Password);

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public static class LoginEndpoint
{
    [WolverinePost("/api/auth/login")]
    public static async Task<IResult> Post(
        LoginRequest request,
        LensoraDbContext dbContext,
        IPasswordHasherService passwordHasher,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var validator = new LoginRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage });
            return Results.ValidationProblem(errors);
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        if (user == null || !passwordHasher.VerifyPassword(user, user.PasswordHash, request.Password))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Invalid Credentials",
                detail: "The email or password provided is incorrect.");
        }

        if (!user.IsActive)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Account Disabled",
                detail: "This account has been deactivated. Please contact support.");
        }

        user.RecordLogin(DateTime.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);

        // Sign in via cookie
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        var response = new AuthResponse(
            Success: true,
            Message: "Login successful.",
            User: new AuthUserDto(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.FullName,
                user.Role,
                user.PhoneNumber,
                user.AvatarUrl
            )
        );

        return Results.Ok(response);
    }
}
