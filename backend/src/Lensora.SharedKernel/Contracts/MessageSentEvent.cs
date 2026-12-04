namespace Lensora.SharedKernel.Contracts;

public record MessageSentEvent(
    Guid RecipientUserId,
    Guid SenderUserId,
    string SenderName,
    string StudioName,
    Guid ThreadId,
    string Preview);
