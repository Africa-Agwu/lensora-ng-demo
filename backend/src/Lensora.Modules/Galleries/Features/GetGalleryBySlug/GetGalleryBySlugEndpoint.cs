using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Galleries.Contracts;
using Lensora.Modules.Galleries.Domain;
using Lensora.Modules.Galleries.Features.GetGalleries;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Galleries.Features.GetGalleryBySlug;

public static class GetGalleryBySlugEndpoint
{
    [WolverineGet("/api/galleries/{slug}")]
    public static async Task<IResult> Get(
        string slug,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var cleanSlug = slug.Trim().ToLowerInvariant();

        var gallery = await dbContext.Set<Gallery>()
            .AsNoTracking()
            .Include(g => g.Media)
            .FirstOrDefaultAsync(g => g.Slug == cleanSlug && g.IsPublished, cancellationToken);

        if (gallery is null)
        {
            return Results.NotFound(new { message = $"Gallery with slug '{slug}' not found." });
        }

        return Results.Ok(GetGalleriesEndpoint.MapToDto(gallery));
    }
}
