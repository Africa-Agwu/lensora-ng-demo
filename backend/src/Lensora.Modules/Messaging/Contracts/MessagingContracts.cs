namespace Lensora.Modules.Messaging.Contracts;

public record MessageDto(
    Guid Id,
    Guid ThreadId,
    Guid SenderUserId,
    string SenderRole,
    string Content,
    DateTime? ReadAtUtc,
    DateTime CreatedAtUtc,
    DateTime? EditedAtUtc = null
);

public record MessageThreadDto(
    Guid Id,
    Guid StudioId,
    string StudioName,
    Guid CustomerUserId,
    string CustomerName,
    Guid? BookingId,
    string Subject,
    DateTime LastMessageAtUtc,
    MessageDto? LatestMessage
);

public record SendMessageRequest(
    Guid StudioId,
    Guid? ThreadId,
    Guid? BookingId,
    string Content,
    Guid? RecipientUserId = null
);

public record EditMessageRequest(
    string Content
);
