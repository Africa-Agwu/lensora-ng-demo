using System.Text.Json;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Services.Contracts;
using Lensora.Modules.Services.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Services.Features.GetPackages;

public static class GetStudioPackagesEndpoint
{
    [WolverineGet("/api/studios/{studioId:guid}/packages")]
    public static async Task<IResult> Get(
        Guid studioId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var packages = await dbContext.Set<ServicePackage>()
            .AsNoTracking()
            .Include(p => p.AddOns)
            .Where(p => p.StudioId == studioId && p.IsActive)
            .ToListAsync(cancellationToken);

        var dtos = packages.Select(MapToDto).ToList();
        return Results.Ok(dtos);
    }

    public static ServicePackageDto MapToDto(ServicePackage p)
    {
        List<string> deliverables;
        try
        {
            deliverables = JsonSerializer.Deserialize<List<string>>(p.DeliverablesJson) ?? new List<string>();
        }
        catch
        {
            deliverables = new List<string>();
        }

        var addOns = p.AddOns.Select(a => new ServiceAddOnDto(
            a.Id,
            a.PackageId,
            a.Name,
            a.Description,
            a.Price.AmountMinorUnits,
            a.Price.AmountMajor,
            a.Price.Currency
        )).ToList();

        return new ServicePackageDto(
            p.Id,
            p.StudioId,
            p.Name,
            p.Tagline,
            p.Price.AmountMinorUnits,
            p.Price.AmountMajor,
            p.Price.Currency,
            p.DurationHours,
            p.TurnaroundDays,
            deliverables,
            p.IsPopular,
            addOns
        );
    }
}
