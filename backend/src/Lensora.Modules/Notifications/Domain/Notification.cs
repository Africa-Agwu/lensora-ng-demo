using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Notifications.Domain;

public enum NotificationChannel
{
    InApp = 1,
    Email = 2,
    Sms = 3
}

public enum NotificationCategory
{
    Booking = 1,
    Payment = 2,
    Message = 3,
    Gallery = 4,
    Review = 5,
    System = 6
}

public class Notification : Entity<Guid>
{
    private Notification() { } // EF Core

    public Guid RecipientUserId { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public NotificationCategory Category { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public string? ActionUrl { get; private set; }
    public Guid? ReferenceId { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime? ReadAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Notification Create(
        Guid recipientUserId,
        NotificationCategory category,
        string title,
        string body,
        string? actionUrl = null,
        Guid? referenceId = null,
        NotificationChannel channel = NotificationChannel.InApp,
        DateTime? nowUtc = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Body is required.", nameof(body));

        return new Notification
        {
            Id = id ?? Guid.NewGuid(),
            RecipientUserId = recipientUserId,
            Channel = channel,
            Category = category,
            Title = title.Trim(),
            Body = body.Trim(),
            ActionUrl = actionUrl,
            ReferenceId = referenceId,
            IsRead = false,
            CreatedAtUtc = nowUtc ?? DateTime.UtcNow
        };
    }

    public void MarkAsRead(DateTime? nowUtc = null)
    {
        if (IsRead) return;
        IsRead = true;
        ReadAtUtc = nowUtc ?? DateTime.UtcNow;
    }
}
