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
using Wolverine;
using Wolverine.Http;

namespace Lensora.Modules.Identity.Features.Register;

public record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Role = UserRoles.Customer,
    string? PhoneNumber = null,
    string? StudioName = null
);

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).WithMessage("Password must be at least 8 characters long.");
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role)
            .Must(role => string.IsNullOrEmpty(role) || UserRoles.IsValid(role))
            .WithMessage("Invalid role specified.");
    }
}

public static class RegisterEndpoint
{
    [WolverinePost("/api/auth/register")]
    public static async Task<IResult> Post(
        RegisterRequest request,
        LensoraDbContext dbContext,
        IPasswordHasherService passwordHasher,
        IMessageBus bus,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        var validator = new RegisterRequestValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.ToDictionary(e => e.PropertyName, e => new[] { e.ErrorMessage });
            return Results.ValidationProblem(errors);
        }

        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var existingUser = await dbContext.Set<User>()
            .AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);

        if (existingUser)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "User Already Exists",
                detail: $"An account with email '{request.Email}' already exists.");
        }

        var role = string.IsNullOrWhiteSpace(request.Role) ? UserRoles.Customer : request.Role;
        var user = User.Create(
            email: request.Email,
            passwordHash: "temp",
            firstName: request.FirstName,
            lastName: request.LastName,
            role: role,
            phoneNumber: request.PhoneNumber);

        var passwordHash = passwordHasher.HashPassword(user, request.Password);
        user.SetPasswordHash(passwordHash);

        dbContext.Set<User>().Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        // Invoke domain event handlers synchronously
        await bus.InvokeAsync(new UserRegisteredEvent(
            user.Id,
            user.Email,
            user.Role,
            user.FirstName,
            user.LastName,
            request.StudioName
        ), cancellationToken);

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
            Message: "Registration successful.",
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
