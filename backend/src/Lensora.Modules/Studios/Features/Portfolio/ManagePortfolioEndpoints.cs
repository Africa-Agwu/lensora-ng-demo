using System.Security.Claims;
using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Studios.Features.Portfolio;

public static class ManagePortfolioEndpoints
{
    internal static async Task<IResult?> EnsureCanManageStudioAsync(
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

    internal static StudioPortfolioItemDto MapToDto(StudioPortfolioItem item) =>
        new(
            item.Id,
            item.StudioId,
            item.Title,
            item.Category,
            item.MediaType,
            item.MediaUrl,
            item.ThumbnailUrl,
            item.VideoUrl,
            item.ClientName,
            item.Year,
            item.Aspect,
            item.SortOrder,
            item.CreatedAtUtc);

    [WolverineGet("/api/studios/{studioId:guid}/portfolio")]
    public static async Task<IResult> List(
        Guid studioId,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var items = await dbContext.Set<StudioPortfolioItem>()
            .AsNoTracking()
            .Where(p => p.StudioId == studioId)
            .OrderBy(p => p.SortOrder)
            .ThenByDescending(p => p.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Results.Ok(items.Select(MapToDto).ToList());
    }

    [WolverinePost("/api/studios/{studioId:guid}/portfolio")]
    public static async Task<IResult> Add(
        Guid studioId,
        CreatePortfolioItemRequest request,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var authError = await EnsureCanManageStudioAsync(studioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        try
        {
            var nextOrder = await dbContext.Set<StudioPortfolioItem>()
                .Where(p => p.StudioId == studioId)
                .CountAsync(cancellationToken);

            var item = StudioPortfolioItem.Create(
                studioId: studioId,
                title: request.Title,
                category: request.Category,
                mediaType: request.MediaType,
                mediaUrl: request.MediaUrl,
                thumbnailUrl: request.ThumbnailUrl,
                videoUrl: request.VideoUrl,
                clientName: request.ClientName,
                year: request.Year,
                aspect: request.Aspect,
                sortOrder: nextOrder);

            dbContext.Set<StudioPortfolioItem>().Add(item);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/studios/{studioId}/portfolio/{item.Id}", MapToDto(item));
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    [WolverineDelete("/api/studios/{studioId:guid}/portfolio/{itemId:guid}")]
    public static async Task<IResult> Delete(
        Guid studioId,
        Guid itemId,
        HttpContext httpContext,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var authError = await EnsureCanManageStudioAsync(studioId, httpContext, dbContext, cancellationToken);
        if (authError is not null) return authError;

        var item = await dbContext.Set<StudioPortfolioItem>()
            .FirstOrDefaultAsync(p => p.Id == itemId && p.StudioId == studioId, cancellationToken);

        if (item is null)
        {
            return Results.NotFound(new { message = "Portfolio item not found." });
        }

        dbContext.Set<StudioPortfolioItem>().Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}
