using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Messaging.Domain;

public class MessageThread : AggregateRoot<Guid>
{
    private readonly List<Message> _messages = new();

    private MessageThread() : base(Guid.NewGuid())
    {
        Subject = string.Empty;
        LastMessageAtUtc = DateTime.UtcNow;
    }

    public Guid StudioId { get; private set; }
    public Guid CustomerUserId { get; private set; }
    public Guid? BookingId { get; private set; }
    public string Subject { get; private set; }
    public DateTime LastMessageAtUtc { get; private set; }

    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    public static MessageThread Create(
        Guid studioId,
        Guid customerUserId,
        string subject,
        Guid? bookingId = null,
        Guid? id = null)
    {
        if (studioId == Guid.Empty) throw new ArgumentException("Studio ID is required.", nameof(studioId));
        if (customerUserId == Guid.Empty) throw new ArgumentException("Customer user ID is required.", nameof(customerUserId));

        return new MessageThread
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            CustomerUserId = customerUserId,
            BookingId = bookingId,
            Subject = string.IsNullOrWhiteSpace(subject) ? "Booking Inquiry" : subject.Trim(),
            LastMessageAtUtc = DateTime.UtcNow
        };
    }

    public Message AddMessage(Guid senderUserId, string senderRole, string content)
    {
        var message = Message.Create(Id, senderUserId, senderRole, content);
        _messages.Add(message);
        LastMessageAtUtc = DateTime.UtcNow;
        return message;
    }
}
