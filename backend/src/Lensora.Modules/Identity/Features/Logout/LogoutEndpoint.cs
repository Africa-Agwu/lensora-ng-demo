using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Wolverine.Http;

namespace Lensora.Modules.Identity.Features.Logout;

public static class LogoutEndpoint
{
    [WolverinePost("/api/auth/logout")]
    public static async Task<IResult> Post(HttpContext httpContext)
    {
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Results.Ok(new { success = true, message = "Logged out successfully." });
    }
}
