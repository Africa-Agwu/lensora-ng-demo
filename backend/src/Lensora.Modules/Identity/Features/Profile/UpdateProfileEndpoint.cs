using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Domain;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Identity.Features.Profile;

public record UpdateUserProfileRequest(
    string FirstName,
    string LastName,
    string? PhoneNumber = null,
    string? AvatarUrl = null);

public static class UpdateProfileEndpoint
{
    [WolverinePut("/api/auth/profile")]
    public static async Task<IResult> Put(
        UpdateUserProfileRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
        {
            return Results.BadRequest(new { message = "First name and last name are required." });
        }

        var user = await dbContext.Set<User>().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return Results.NotFound();
        }

        user.UpdateProfile(request.FirstName, request.LastName, request.PhoneNumber, request.AvatarUrl);
        await dbContext.SaveChangesAsync(cancellationToken);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return Results.Ok(new AuthUserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.FullName,
            user.Role,
            user.PhoneNumber,
            user.AvatarUrl));
    }
}
