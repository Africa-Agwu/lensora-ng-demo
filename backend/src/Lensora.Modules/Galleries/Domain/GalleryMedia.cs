using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Galleries.Domain;

public class GalleryMedia : Entity<Guid>
{
    private GalleryMedia() : base(Guid.NewGuid())
    {
        Title = string.Empty;
        MediaUrl = string.Empty;
        ThumbnailUrl = string.Empty;
        AspectRatio = "landscape";
        Category = "General";
        IsFavorite = false;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid GalleryId { get; private set; }
    public string Title { get; private set; }
    public string MediaUrl { get; private set; }
    public string ThumbnailUrl { get; private set; }
    public string AspectRatio { get; private set; }
    public string Category { get; private set; }
    public bool IsFavorite { get; private set; }
    public int SortOrder { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static GalleryMedia Create(
        Guid galleryId,
        string title,
        string mediaUrl,
        string thumbnailUrl,
        string aspectRatio = "landscape",
        string category = "General",
        int sortOrder = 0,
        bool isFavorite = false,
        Guid? id = null)
    {
        return new GalleryMedia
        {
            Id = id ?? Guid.NewGuid(),
            GalleryId = galleryId,
            Title = title.Trim(),
            MediaUrl = mediaUrl.Trim(),
            ThumbnailUrl = thumbnailUrl.Trim(),
            AspectRatio = aspectRatio,
            Category = category.Trim(),
            SortOrder = sortOrder,
            IsFavorite = isFavorite,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void ToggleFavorite()
    {
        IsFavorite = !IsFavorite;
    }
}
