using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Reviews.Domain;

public class Review : AggregateRoot<Guid>
{
    private Review() : base(Guid.NewGuid())
    {
        AuthorName = string.Empty;
        AuthorAvatarUrl = string.Empty;
        Comment = string.Empty;
        ShootType = "Weddings";
        Rating = 5;
        IsVerifiedBooking = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid StudioId { get; private set; }
    public Guid CustomerUserId { get; private set; }
    public Guid? BookingId { get; private set; }
    public string AuthorName { get; private set; }
    public string AuthorAvatarUrl { get; private set; }
    public int Rating { get; private set; }
    public string Comment { get; private set; }
    public string ShootType { get; private set; }
    public bool IsVerifiedBooking { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Review Create(
        Guid studioId,
        Guid customerUserId,
        string authorName,
        string authorAvatarUrl,
        int rating,
        string comment,
        string shootType = "Weddings",
        Guid? bookingId = null,
        bool isVerifiedBooking = true,
        Guid? id = null)
    {
        if (studioId == Guid.Empty) throw new ArgumentException("Studio ID is required.", nameof(studioId));
        if (string.IsNullOrWhiteSpace(authorName)) throw new ArgumentException("Author name is required.", nameof(authorName));
        if (string.IsNullOrWhiteSpace(comment)) throw new ArgumentException("Review comment is required.", nameof(comment));

        return new Review
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            CustomerUserId = customerUserId,
            BookingId = bookingId,
            AuthorName = authorName.Trim(),
            AuthorAvatarUrl = authorAvatarUrl?.Trim() ?? string.Empty,
            Rating = Math.Clamp(rating, 1, 5),
            Comment = comment.Trim(),
            ShootType = shootType.Trim(),
            IsVerifiedBooking = isVerifiedBooking,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
