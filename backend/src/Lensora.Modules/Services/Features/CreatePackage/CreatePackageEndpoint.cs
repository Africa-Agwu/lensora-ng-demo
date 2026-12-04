using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Services.Contracts;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Services.Features.GetPackages;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.AspNetCore.Http;
using Wolverine.Http;

namespace Lensora.Modules.Services.Features.CreatePackage;

public static class CreatePackageEndpoint
{
    [WolverinePost("/api/packages")]
    public static async Task<IResult> Post(
        CreatePackageRequest request,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var price = Money.FromMinor(request.PriceMinorUnits, request.Currency ?? "NGN");

        var package = ServicePackage.Create(
            request.StudioId,
            request.Name,
            request.Tagline,
            price,
            request.DurationHours,
            request.TurnaroundDays,
            request.Deliverables,
            request.IsPopular
        );

        dbContext.Set<ServicePackage>().Add(package);
        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = GetStudioPackagesEndpoint.MapToDto(package);
        return Results.Created($"/api/packages/{package.Id}", dto);
    }
}
