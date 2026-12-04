using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Notifications.Domain;

public class NotificationPreference : Entity<Guid>
{
    private NotificationPreference() { } // EF Core

    public Guid UserId { get; private set; }
    public bool EmailBookings { get; private set; }
    public bool EmailMessages { get; private set; }
    public bool EmailMarketing { get; private set; }
    public bool InAppAll { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static NotificationPreference CreateDefault(Guid userId, DateTime? nowUtc = null)
    {
        return new NotificationPreference
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            EmailBookings = true,
            EmailMessages = true,
            EmailMarketing = false,
            InAppAll = true,
            UpdatedAtUtc = nowUtc ?? DateTime.UtcNow
        };
    }

    public void Update(bool emailBookings, bool emailMessages, bool emailMarketing, bool inAppAll, DateTime? nowUtc = null)
    {
        EmailBookings = emailBookings;
        EmailMessages = emailMessages;
        EmailMarketing = emailMarketing;
        InAppAll = inAppAll;
        UpdatedAtUtc = nowUtc ?? DateTime.UtcNow;
    }
}
