using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Messaging.Domain;

public class Message : Entity<Guid>
{
    public static readonly TimeSpan EditWindow = TimeSpan.FromMinutes(10);

    private Message() : base(Guid.NewGuid())
    {
        Content = string.Empty;
        SenderRole = "Customer";
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid ThreadId { get; private set; }
    public Guid SenderUserId { get; private set; }
    public string SenderRole { get; private set; }
    public string Content { get; private set; }
    public DateTime? ReadAtUtc { get; private set; }
    public DateTime? EditedAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Message Create(
        Guid threadId,
        Guid senderUserId,
        string senderRole,
        string content,
        Guid? id = null,
        DateTime? createdAtUtc = null)
    {
        if (threadId == Guid.Empty) throw new ArgumentException("Thread ID is required.", nameof(threadId));
        if (senderUserId == Guid.Empty) throw new ArgumentException("Sender user ID is required.", nameof(senderUserId));
        if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Message content cannot be empty.", nameof(content));

        return new Message
        {
            Id = id ?? Guid.NewGuid(),
            ThreadId = threadId,
            SenderUserId = senderUserId,
            SenderRole = senderRole?.Trim() ?? "Customer",
            Content = content.Trim(),
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow
        };
    }

    public bool CanEdit(DateTime nowUtc) => nowUtc - CreatedAtUtc <= EditWindow;

    public void EditContent(string newContent, DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(newContent))
            throw new ArgumentException("Message content cannot be empty.", nameof(newContent));
        if (!CanEdit(nowUtc))
            throw new InvalidOperationException("Messages can only be edited within 10 minutes of sending.");

        Content = newContent.Trim();
        EditedAtUtc = nowUtc;
    }

    public void MarkRead()
    {
        ReadAtUtc = DateTime.UtcNow;
    }
}
