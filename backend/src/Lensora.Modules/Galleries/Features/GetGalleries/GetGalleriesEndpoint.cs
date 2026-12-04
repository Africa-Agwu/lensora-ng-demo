using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Galleries.Contracts;
using Lensora.Modules.Galleries.Domain;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Galleries.Features.GetGalleries;

public static class GetGalleriesEndpoint
{
    [WolverineGet("/api/galleries")]
    public static async Task<IResult> Get(
        Guid? studioId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Set<Gallery>()
            .AsNoTracking()
            .Include(g => g.Media)
            .Where(g => g.IsPublished);

        if (studioId.HasValue)
        {
            query = query.Where(g => g.StudioId == studioId.Value);
        }

        var galleries = await query.OrderByDescending(g => g.CreatedAtUtc).ToListAsync(cancellationToken);
        var dtos = galleries.Select(MapToDto).ToList();
        return Results.Ok(dtos);
    }

    [WolverineGet("/api/galleries/my")]
    public static async Task<IResult> GetMine(
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        var ownedStudioIds = await dbContext.Set<Studio>()
            .AsNoTracking()
            .Where(s => s.OwnerUserId == userId)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var managedStudioIds = await dbContext.Set<StudioMember>()
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => m.StudioId)
            .ToListAsync(cancellationToken);

        var studioScope = ownedStudioIds.Concat(managedStudioIds).Distinct().ToList();

        var galleries = await dbContext.Set<Gallery>()
            .AsNoTracking()
            .Include(g => g.Media)
            .Where(g => g.CustomerUserId == userId || studioScope.Contains(g.StudioId))
            .OrderByDescending(g => g.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Results.Ok(galleries.Select(MapToDto).ToList());
    }

    public static GalleryDto MapToDto(Gallery g)
    {
        var mediaDtos = g.Media
            .OrderBy(m => m.SortOrder)
            .Select(m => new GalleryMediaDto(
                m.Id,
                m.GalleryId,
                m.Title,
                m.MediaUrl,
                m.ThumbnailUrl,
                m.AspectRatio,
                m.Category,
                m.IsFavorite,
                m.SortOrder
            )).ToList();

        return new GalleryDto(
            g.Id,
            g.StudioId,
            g.Title,
            g.Slug,
            g.CoverImageUrl,
            g.ShootDate,
            g.IsPublished,
            mediaDtos.Count,
            mediaDtos.Count(m => m.IsFavorite),
            mediaDtos,
            g.BookingId,
            g.CustomerUserId
        );
    }
}
