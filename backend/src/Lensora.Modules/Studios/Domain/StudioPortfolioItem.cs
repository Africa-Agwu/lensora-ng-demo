using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Studios.Domain;

public class StudioPortfolioItem : Entity<Guid>
{
    private StudioPortfolioItem() : base(Guid.NewGuid()) { }

    public Guid StudioId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string MediaType { get; private set; } = "image"; // "image" | "video"
    public string MediaUrl { get; private set; } = string.Empty;
    public string ThumbnailUrl { get; private set; } = string.Empty;
    public string? VideoUrl { get; private set; }
    public string? ClientName { get; private set; }
    public string Year { get; private set; } = "2026";
    public string Aspect { get; private set; } = "landscape";
    public int SortOrder { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static StudioPortfolioItem Create(
        Guid studioId,
        string title,
        string category,
        string mediaType,
        string mediaUrl,
        string? thumbnailUrl = null,
        string? videoUrl = null,
        string? clientName = null,
        string? year = null,
        string? aspect = null,
        int sortOrder = 0,
        Guid? id = null)
    {
        if (studioId == Guid.Empty) throw new ArgumentException("Studio ID is required.", nameof(studioId));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));

        var normalizedType = string.Equals(mediaType, "video", StringComparison.OrdinalIgnoreCase)
            ? "video"
            : "image";

        var cleanMediaUrl = mediaUrl?.Trim() ?? string.Empty;
        var cleanVideoUrl = normalizedType == "video"
            ? (string.IsNullOrWhiteSpace(videoUrl) ? cleanMediaUrl : videoUrl.Trim())
            : null;

        if (normalizedType == "image" && string.IsNullOrWhiteSpace(cleanMediaUrl))
            throw new ArgumentException("Media URL is required for photos.", nameof(mediaUrl));
        if (normalizedType == "video" && string.IsNullOrWhiteSpace(cleanVideoUrl))
            throw new ArgumentException("Video URL is required for videos.", nameof(videoUrl));

        var cleanThumb = string.IsNullOrWhiteSpace(thumbnailUrl)
            ? (normalizedType == "image"
                ? cleanMediaUrl
                : "https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1000&q=80")
            : thumbnailUrl.Trim();

        var normalizedAspect = aspect?.ToLowerInvariant() switch
        {
            "portrait" => "portrait",
            "square" => "square",
            _ => "landscape"
        };

        return new StudioPortfolioItem
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            Title = title.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? "Portfolio" : category.Trim(),
            MediaType = normalizedType,
            MediaUrl = string.IsNullOrWhiteSpace(cleanMediaUrl) ? cleanThumb : cleanMediaUrl,
            ThumbnailUrl = cleanThumb,
            VideoUrl = cleanVideoUrl,
            ClientName = clientName?.Trim(),
            Year = string.IsNullOrWhiteSpace(year) ? DateTime.UtcNow.Year.ToString() : year.Trim(),
            Aspect = normalizedAspect,
            SortOrder = sortOrder,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
