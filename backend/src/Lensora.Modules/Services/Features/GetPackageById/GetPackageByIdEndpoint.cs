using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Services.Features.GetPackages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Services.Features.GetPackageById;

public static class GetPackageByIdEndpoint
{
    [WolverineGet("/api/packages/{id:guid}")]
    public static async Task<IResult> Get(
        Guid id,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var package = await dbContext.Set<ServicePackage>()
            .AsNoTracking()
            .Include(p => p.AddOns)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive, cancellationToken);

        if (package is null)
        {
            return Results.NotFound(new { message = $"Package with ID '{id}' not found." });
        }

        return Results.Ok(GetStudioPackagesEndpoint.MapToDto(package));
    }
}
