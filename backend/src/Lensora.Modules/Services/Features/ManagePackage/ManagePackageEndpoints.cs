using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Services.Contracts;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Services.Features.GetPackages;
using Lensora.Modules.Studios.Domain;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Services.Features.ManagePackage;

public record CreateAddOnRequest(string Name, string Description, long PriceMinorUnits, string Currency = "NGN");

public static class PackageOwnershipHelper
{
    public static async Task<IResult?> EnsureCanManageStudioAsync(
        Guid studioId,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var studio = await dbContext.Set<Studio>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == studioId, cancellationToken);

        if (studio is null)
        {
            return Results.NotFound(new { message = "Studio not found." });
        }

        if (studio.OwnerUserId == userId) return null;

        var isManager = await dbContext.Set<StudioMember>()
            .AsNoTracking()
            .AnyAsync(m => m.StudioId == studioId && m.UserId == userId &&
                (m.Role == StudioMemberRole.Owner || m.Role == StudioMemberRole.Manager), cancellationToken);

        return isManager ? null : Results.Forbid();
    }
}

public static class UpdatePackageEndpoint
{
    [WolverinePut("/api/packages/{id:guid}")]
    public static async Task<IResult> Put(
        Guid id,
        UpdatePackageRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var package = await dbContext.Set<ServicePackage>()
            .Include(p => p.AddOns)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (package is null)
        {
            return Results.NotFound(new { message = $"Package '{id}' not found." });
        }

        var authError = await PackageOwnershipHelper.EnsureCanManageStudioAsync(
            package.StudioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        var price = Money.FromMinor(request.PriceMinorUnits, request.Currency ?? "NGN");
        package.Update(
            request.Name,
            request.Tagline,
            price,
            request.DurationHours,
            request.TurnaroundDays,
            request.Deliverables,
            request.IsPopular,
            request.IsActive);

        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(GetStudioPackagesEndpoint.MapToDto(package));
    }
}

public static class DeletePackageEndpoint
{
    [WolverineDelete("/api/packages/{id:guid}")]
    public static async Task<IResult> Delete(
        Guid id,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var package = await dbContext.Set<ServicePackage>()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (package is null)
        {
            return Results.NotFound(new { message = $"Package '{id}' not found." });
        }

        var authError = await PackageOwnershipHelper.EnsureCanManageStudioAsync(
            package.StudioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        package.Deactivate();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}

public static class PackageAddOnEndpoints
{
    [WolverinePost("/api/packages/{packageId:guid}/addons")]
    public static async Task<IResult> AddAddOn(
        Guid packageId,
        CreateAddOnRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var package = await dbContext.Set<ServicePackage>()
            .Include(p => p.AddOns)
            .FirstOrDefaultAsync(p => p.Id == packageId, cancellationToken);

        if (package is null)
        {
            return Results.NotFound(new { message = $"Package '{packageId}' not found." });
        }

        var authError = await PackageOwnershipHelper.EnsureCanManageStudioAsync(
            package.StudioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        var price = Money.FromMinor(request.PriceMinorUnits, request.Currency ?? "NGN");
        var addOn = ServiceAddOn.Create(package.Id, request.Name, request.Description, price);
        dbContext.Set<ServiceAddOn>().Add(addOn);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/packages/{package.Id}/addons/{addOn.Id}", new ServiceAddOnDto(
            addOn.Id,
            addOn.PackageId,
            addOn.Name,
            addOn.Description,
            addOn.Price.AmountMinorUnits,
            addOn.Price.AmountMajor,
            addOn.Price.Currency));
    }

    [WolverineDelete("/api/packages/{packageId:guid}/addons/{addOnId:guid}")]
    public static async Task<IResult> DeleteAddOn(
        Guid packageId,
        Guid addOnId,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var package = await dbContext.Set<ServicePackage>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == packageId, cancellationToken);

        if (package is null)
        {
            return Results.NotFound(new { message = $"Package '{packageId}' not found." });
        }

        var authError = await PackageOwnershipHelper.EnsureCanManageStudioAsync(
            package.StudioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        var addOn = await dbContext.Set<ServiceAddOn>()
            .FirstOrDefaultAsync(a => a.Id == addOnId && a.PackageId == packageId, cancellationToken);

        if (addOn is null)
        {
            return Results.NotFound(new { message = "Add-on not found." });
        }

        dbContext.Set<ServiceAddOn>().Remove(addOn);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }
}
