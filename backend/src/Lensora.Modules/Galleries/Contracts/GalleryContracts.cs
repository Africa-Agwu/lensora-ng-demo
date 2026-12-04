namespace Lensora.Modules.Galleries.Contracts;

public record GalleryMediaDto(
    Guid Id,
    Guid GalleryId,
    string Title,
    string MediaUrl,
    string ThumbnailUrl,
    string AspectRatio,
    string Category,
    bool IsFavorite,
    int SortOrder
);

public record GalleryDto(
    Guid Id,
    Guid StudioId,
    string Title,
    string Slug,
    string CoverImageUrl,
    DateOnly? ShootDate,
    bool IsPublished,
    int MediaCount,
    int FavoritesCount,
    IReadOnlyList<GalleryMediaDto> Media,
    Guid? BookingId = null,
    Guid? CustomerUserId = null
);

public record ToggleFavoriteResponse(
    Guid MediaId,
    bool IsFavorite
);

public record DeliverMediaItemInput(
    string Title,
    string MediaUrl,
    string? ThumbnailUrl = null,
    string AspectRatio = "landscape",
    string Category = "Delivered Proof"
);

public record DeliverBookingGalleryRequest(
    Guid BookingId,
    string? Title,
    string? CoverImageUrl,
    IReadOnlyList<DeliverMediaItemInput> Items,
    bool MarkBookingCompleted = true
);
