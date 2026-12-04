using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Galleries.Domain;

public class Gallery : AggregateRoot<Guid>
{
    private readonly List<GalleryMedia> _media = new();

    private Gallery() : base(Guid.NewGuid())
    {
        Title = string.Empty;
        Slug = string.Empty;
        CoverImageUrl = string.Empty;
        IsPublished = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid StudioId { get; private set; }
    public Guid? CustomerUserId { get; private set; }
    public Guid? BookingId { get; private set; }
    public string Title { get; private set; }
    public string Slug { get; private set; }
    public string CoverImageUrl { get; private set; }
    public DateOnly? ShootDate { get; private set; }
    public bool IsPublished { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public IReadOnlyCollection<GalleryMedia> Media => _media.AsReadOnly();

    public static Gallery Create(
        Guid studioId,
        string title,
        string slug,
        string coverImageUrl,
        Guid? customerUserId = null,
        DateOnly? shootDate = null,
        Guid? id = null,
        Guid? bookingId = null)
    {
        return new Gallery
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            CustomerUserId = customerUserId,
            BookingId = bookingId,
            Title = title.Trim(),
            Slug = slug.Trim().ToLowerInvariant(),
            CoverImageUrl = coverImageUrl.Trim(),
            ShootDate = shootDate,
            IsPublished = true,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public GalleryMedia AddMedia(
        string title,
        string mediaUrl,
        string thumbnailUrl,
        string aspectRatio = "landscape",
        string category = "General",
        int sortOrder = 0,
        bool isFavorite = false,
        Guid? id = null)
    {
        var item = GalleryMedia.Create(Id, title, mediaUrl, thumbnailUrl, aspectRatio, category, sortOrder, isFavorite, id);
        _media.Add(item);
        return item;
    }
}
