using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Payments.Domain;

public class LedgerEntry : Entity<Guid>
{
    private LedgerEntry() : base(Guid.NewGuid())
    {
        Description = string.Empty;
        Amount = Money.Zero("NGN");
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid BookingId { get; private set; }
    public Guid? TransactionId { get; private set; }
    public LedgerAccount Account { get; private set; }
    public LedgerEntryDirection Direction { get; private set; }
    public Money Amount { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static LedgerEntry Create(
        Guid bookingId,
        Guid? transactionId,
        LedgerAccount account,
        LedgerEntryDirection direction,
        Money amount,
        string description,
        Guid? id = null)
    {
        return new LedgerEntry
        {
            Id = id ?? Guid.NewGuid(),
            BookingId = bookingId,
            TransactionId = transactionId,
            Account = account,
            Direction = direction,
            Amount = amount,
            Description = description.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
