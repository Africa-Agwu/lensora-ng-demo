using System.Text.Json;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Administration.Contracts;
using Lensora.Modules.Administration.Domain;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Administration.Features.Studios;

public static class AdminStudiosEndpoints
{
    [WolverineGet("/api/admin/studios")]
    public static async Task<IResult> List(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out _, out _);
        if (authError is not null) return authError;

        var studios = await dbContext.Set<Studio>()
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedAtUtc)
            .Select(s => new AdminStudioDto(
                s.Id,
                s.Name,
                s.Slug,
                s.Category,
                s.City,
                s.Country,
                s.IsVerified,
                s.IsPublished,
                s.AcceptsBookings,
                s.RatingAverage,
                s.ReviewCount,
                s.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Results.Ok(studios);
    }

    [WolverinePatch("/api/admin/studios/{id:guid}/verification")]
    public static async Task<IResult> UpdateVerification(
        Guid id,
        UpdateStudioVerificationRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out var adminId, out var adminEmail);
        if (authError is not null) return authError;

        var studio = await dbContext.Set<Studio>().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (studio is null)
        {
            return Results.NotFound(new { message = $"Studio '{id}' not found." });
        }

        if (request.IsVerified) studio.Verify();
        else studio.Unverify();

        var audit = AuditLog.Record(
            adminId,
            adminEmail,
            request.IsVerified ? "StudioVerified" : "StudioUnverified",
            "Studio",
            studio.Id.ToString(),
            JsonSerializer.Serialize(new { studio.Name, request.Reason }),
            dateTimeProvider.UtcNow);

        dbContext.Set<AuditLog>().Add(audit);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new AdminStudioDto(
            studio.Id,
            studio.Name,
            studio.Slug,
            studio.Category,
            studio.City,
            studio.Country,
            studio.IsVerified,
            studio.IsPublished,
            studio.AcceptsBookings,
            studio.RatingAverage,
            studio.ReviewCount,
            studio.CreatedAtUtc));
    }
}
