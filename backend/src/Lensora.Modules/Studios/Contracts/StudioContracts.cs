namespace Lensora.Modules.Studios.Contracts;

public record StudioDto(
    Guid Id,
    Guid OwnerUserId,
    string Name,
    string Slug,
    string? Tagline,
    string? Bio,
    string Category,
    string City,
    string State,
    string Country,
    string? Address,
    string? ContactPhone,
    string? ContactEmail,
    string? InstagramHandle,
    string? ProfileImageUrl,
    string? CoverImageUrl,
    bool IsVerified,
    bool AcceptsBookings,
    double RatingAverage,
    int ReviewCount,
    int CompletedShootsCount,
    string BookingUrl
);

public record UpdateStudioRequest(
    string Name,
    string? Tagline,
    string? Bio,
    string Category,
    string City,
    string State,
    string Country,
    string? Address,
    string? ContactPhone,
    string? InstagramHandle,
    string? ProfileImageUrl,
    string? CoverImageUrl,
    bool? AcceptsBookings
);

public record StudioPortfolioItemDto(
    Guid Id,
    Guid StudioId,
    string Title,
    string Category,
    string MediaType,
    string MediaUrl,
    string ThumbnailUrl,
    string? VideoUrl,
    string? ClientName,
    string Year,
    string Aspect,
    int SortOrder,
    DateTime CreatedAtUtc
);

public record CreatePortfolioItemRequest(
    string Title,
    string Category,
    string MediaType,
    string MediaUrl,
    string? ThumbnailUrl = null,
    string? VideoUrl = null,
    string? ClientName = null,
    string? Year = null,
    string? Aspect = "landscape"
);
