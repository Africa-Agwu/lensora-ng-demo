namespace Lensora.Modules.Discovery.Contracts;

public record CreativeCardDto(
    Guid Id,
    string Name,
    string Slug,
    string Tagline,
    string Category,
    string City,
    string State,
    string Country,
    string ProfileImageUrl,
    string CoverImageUrl,
    double RatingAverage,
    int ReviewCount,
    int CompletedShootsCount,
    long StartingPriceMinorUnits,
    decimal StartingPriceMajor,
    string Currency,
    bool IsVerified,
    bool AcceptsBookings,
    string BookingUrl
);

public record SearchCreativesRequest(
    string? Query = null,
    string? City = null,
    string? Category = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? VerifiedOnly = null,
    int Page = 1,
    int PageSize = 12
);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
