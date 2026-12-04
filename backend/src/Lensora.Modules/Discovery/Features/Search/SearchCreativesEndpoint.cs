using Lensora.Infrastructure.Persistence;
using Lensora.Modules.Discovery.Contracts;
using Lensora.Modules.Services.Domain;
using Lensora.Modules.Studios.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Wolverine.Http;

namespace Lensora.Modules.Discovery.Features.Search;

public static class SearchCreativesEndpoint
{
    [WolverineGet("/api/discovery/creatives")]
    public static async Task<IResult> Search(
        string? query,
        string? city,
        string? category,
        bool? verifiedOnly,
        int? page,
        int? pageSize,
        LensoraDbContext dbContext,
        CancellationToken cancellationToken)
    {
        int currentPage = Math.Max(1, page ?? 1);
        int size = Math.Clamp(pageSize ?? 12, 1, 50);

        var studiosQuery = dbContext.Set<Studio>()
            .AsNoTracking()
            .Where(s => s.IsPublished);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var q = query.Trim().ToLower();
            studiosQuery = studiosQuery.Where(s =>
                s.Name.ToLower().Contains(q) ||
                s.Tagline.ToLower().Contains(q) ||
                s.Bio.ToLower().Contains(q) ||
                s.City.ToLower().Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var c = city.Trim().ToLower();
            studiosQuery = studiosQuery.Where(s => s.City.ToLower() == c);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category.Trim().ToLower();
            studiosQuery = studiosQuery.Where(s => s.Category.ToLower().Contains(cat));
        }

        if (verifiedOnly == true)
        {
            studiosQuery = studiosQuery.Where(s => s.IsVerified);
        }

        int totalCount = await studiosQuery.CountAsync(cancellationToken);

        var studios = await studiosQuery
            .OrderByDescending(s => s.RatingAverage)
            .ThenByDescending(s => s.ReviewCount)
            .Skip((currentPage - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        var studioIds = studios.Select(s => s.Id).ToList();

        // Get minimum price package per studio
        var packages = await dbContext.Set<ServicePackage>()
            .AsNoTracking()
            .Where(p => studioIds.Contains(p.StudioId) && p.IsActive)
            .ToListAsync(cancellationToken);

        var minPriceByStudio = packages
            .GroupBy(p => p.StudioId)
            .ToDictionary(
                g => g.Key,
                g => g.MinBy(p => p.Price.AmountMinorUnits)?.Price
            );

        var items = studios.Select(s =>
        {
            var startingPrice = minPriceByStudio.TryGetValue(s.Id, out var price) && price.HasValue
                ? price.Value
                : SharedKernel.ValueObjects.Money.FromMinor(15_000_000, "NGN");

            return new CreativeCardDto(
                s.Id,
                s.Name,
                s.Slug,
                s.Tagline,
                s.Category,
                s.City,
                s.State,
                s.Country,
                s.ProfileImageUrl,
                s.CoverImageUrl,
                s.RatingAverage,
                s.ReviewCount,
                s.CompletedShootsCount,
                startingPrice.AmountMinorUnits,
                startingPrice.AmountMajor,
                startingPrice.Currency,
                s.IsVerified,
                s.AcceptsBookings,
                $"/studio/{s.Slug}"
            );
        }).ToList();

        int totalPages = (int)Math.Ceiling(totalCount / (double)size);

        return Results.Ok(new PagedResult<CreativeCardDto>(items, totalCount, currentPage, size, totalPages));
    }
}
