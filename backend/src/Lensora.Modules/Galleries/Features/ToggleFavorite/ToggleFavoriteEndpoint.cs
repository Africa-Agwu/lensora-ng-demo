using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Galleries.Contracts;
using Lensora.Modules.Galleries.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Galleries.Features.ToggleFavorite;

public static class ToggleFavoriteEndpoint
{
    [WolverinePost("/api/galleries/{galleryId:guid}/media/{mediaId:guid}/favorite")]
    public static async Task<IResult> Post(
        Guid galleryId,
        Guid mediaId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var media = await dbContext.Set<GalleryMedia>()
            .FirstOrDefaultAsync(m => m.Id == mediaId && m.GalleryId == galleryId, cancellationToken);

        if (media is null)
        {
            return Results.NotFound(new { message = "Media item not found in this gallery." });
        }

        media.ToggleFavorite();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Ok(new ToggleFavoriteResponse(media.Id, media.IsFavorite));
    }
}
