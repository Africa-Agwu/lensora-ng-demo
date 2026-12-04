using System.Text.Json;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Administration.Contracts;
using Lensora.Modules.Administration.Domain;
using Lensora.Modules.Identity.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Administration.Features.Users;

public static class AdminUsersEndpoints
{
    [WolverineGet("/api/admin/users")]
    public static async Task<IResult> List(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out _, out _);
        if (authError is not null) return authError;

        var users = await dbContext.Set<User>()
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAtUtc)
            .Select(u => new AdminUserDto(
                u.Id,
                u.Email,
                u.FirstName + " " + u.LastName,
                u.Role,
                u.IsActive,
                u.EmailConfirmed,
                u.CreatedAtUtc,
                u.LastLoginAtUtc))
            .ToListAsync(cancellationToken);

        return Results.Ok(users);
    }

    [WolverinePatch("/api/admin/users/{id:guid}/status")]
    public static async Task<IResult> UpdateStatus(
        Guid id,
        UpdateUserStatusRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out var adminId, out var adminEmail);
        if (authError is not null) return authError;

        if (id == adminId && !request.IsActive)
        {
            return Results.BadRequest(new { message = "Administrators cannot deactivate their own account." });
        }

        var user = await dbContext.Set<User>().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is null)
        {
            return Results.NotFound(new { message = $"User '{id}' not found." });
        }

        if (request.IsActive) user.Activate();
        else user.Deactivate();

        var audit = AuditLog.Record(
            adminId,
            adminEmail,
            request.IsActive ? "UserActivated" : "UserDeactivated",
            "User",
            user.Id.ToString(),
            JsonSerializer.Serialize(new { user.Email, request.Reason }),
            dateTimeProvider.UtcNow);

        dbContext.Set<AuditLog>().Add(audit);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new AdminUserDto(
            user.Id,
            user.Email,
            user.FullName,
            user.Role,
            user.IsActive,
            user.EmailConfirmed,
            user.CreatedAtUtc,
            user.LastLoginAtUtc));
    }
}
