using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Administration.Contracts;
using Lensora.Modules.Administration.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Administration.Features.AuditLogs;

public static class GetAuditLogsEndpoint
{
    [WolverineGet("/api/admin/audit-logs")]
    public static async Task<IResult> Get(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out _, out _);
        if (authError is not null) return authError;

        var clampedLimit = Math.Clamp(limit, 1, 200);

        var logs = await dbContext.Set<AuditLog>()
            .AsNoTracking()
            .OrderByDescending(l => l.CreatedAtUtc)
            .Take(clampedLimit)
            .Select(l => new AuditLogDto(
                l.Id,
                l.ActorUserId,
                l.ActorEmail,
                l.Action,
                l.TargetEntityType,
                l.TargetEntityId,
                l.DetailsJson,
                l.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Results.Ok(logs);
    }
}
