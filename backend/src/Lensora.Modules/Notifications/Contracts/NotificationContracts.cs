namespace Lensora.Modules.Notifications.Contracts;

public record NotificationDto(
    Guid Id,
    string Category,
    string Channel,
    string Title,
    string Body,
    string? ActionUrl,
    Guid? ReferenceId,
    bool IsRead,
    DateTime? ReadAtUtc,
    DateTime CreatedAtUtc);

public record NotificationsListResponse(
    int UnreadCount,
    int TotalCount,
    IReadOnlyList<NotificationDto> Items);

public record NotificationPreferenceDto(
    bool EmailBookings,
    bool EmailMessages,
    bool EmailMarketing,
    bool InAppAll,
    DateTime UpdatedAtUtc);

public record UpdateNotificationPreferencesRequest(
    bool EmailBookings,
    bool EmailMessages,
    bool EmailMarketing,
    bool InAppAll);
