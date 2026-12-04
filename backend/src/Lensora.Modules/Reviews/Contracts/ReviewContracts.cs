namespace Lensora.Modules.Reviews.Contracts;

public record ReviewDto(
    Guid Id,
    Guid StudioId,
    string AuthorName,
    string AuthorAvatarUrl,
    int Rating,
    string Comment,
    string ShootType,
    bool IsVerifiedBooking,
    DateTime CreatedAtUtc
);

public record CreateReviewRequest(
    Guid StudioId,
    Guid? BookingId,
    int Rating,
    string Comment,
    string ShootType
);
