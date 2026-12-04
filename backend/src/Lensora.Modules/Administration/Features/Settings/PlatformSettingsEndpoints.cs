using System.Text.Json;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Administration.Contracts;
using Lensora.Modules.Administration.Domain;
using Lensora.SharedKernel.Primitives;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Administration.Features.Settings;

public static class PlatformSettingsEndpoints
{
    [WolverineGet("/api/admin/settings")]
    public static async Task<IResult> GetAll(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out _, out _);
        if (authError is not null) return authError;

        var settings = await dbContext.Set<PlatformSetting>()
            .AsNoTracking()
            .OrderBy(s => s.Key)
            .Select(s => new PlatformSettingDto(s.Key, s.Value, s.Description, s.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return Results.Ok(settings);
    }

    [WolverinePut("/api/admin/settings/{key}")]
    public static async Task<IResult> Update(
        string key,
        UpdatePlatformSettingRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        IDateTimeProvider dateTimeProvider,
        CancellationToken cancellationToken)
    {
        var authError = AdminAuthHelper.EnsurePlatformAdmin(httpContext, out var adminId, out var adminEmail);
        if (authError is not null) return authError;

        var setting = await dbContext.Set<PlatformSetting>()
            .FirstOrDefaultAsync(s => s.Key == key, cancellationToken);

        if (setting is null)
        {
            return Results.NotFound(new { message = $"Platform setting '{key}' not found." });
        }

        var now = dateTimeProvider.UtcNow;
        var previousValue = setting.Value;
        setting.UpdateValue(request.Value, adminId, now);

        dbContext.Set<AuditLog>().Add(AuditLog.Record(
            adminId,
            adminEmail,
            "PlatformSettingUpdated",
            "PlatformSetting",
            setting.Key,
            JsonSerializer.Serialize(new { previousValue, newValue = setting.Value }),
            now));

        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new PlatformSettingDto(setting.Key, setting.Value, setting.Description, setting.UpdatedAtUtc));
    }
}
