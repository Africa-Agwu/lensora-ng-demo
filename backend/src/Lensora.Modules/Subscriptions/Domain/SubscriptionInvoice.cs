using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Subscriptions.Domain;

public enum InvoiceStatus
{
    Paid = 1,
    Pending = 2,
    Failed = 3
}

public class SubscriptionInvoice : Entity<Guid>
{
    private SubscriptionInvoice() { } // EF Core

    public Guid StudioSubscriptionId { get; private set; }
    public Guid StudioId { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public Money Amount { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public DateTime PeriodStartUtc { get; private set; }
    public DateTime PeriodEndUtc { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }
    public string? PaymentReference { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static SubscriptionInvoice CreatePaid(
        Guid studioSubscriptionId,
        Guid studioId,
        Money amount,
        DateTime periodStartUtc,
        DateTime periodEndUtc,
        string paymentReference,
        DateTime? nowUtc = null,
        Guid? id = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        var shortRef = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

        return new SubscriptionInvoice
        {
            Id = id ?? Guid.NewGuid(),
            StudioSubscriptionId = studioSubscriptionId,
            StudioId = studioId,
            InvoiceNumber = $"INV-{now:yyyyMMdd}-{shortRef}",
            Amount = amount,
            Status = InvoiceStatus.Paid,
            PeriodStartUtc = periodStartUtc,
            PeriodEndUtc = periodEndUtc,
            PaidAtUtc = now,
            PaymentReference = paymentReference,
            CreatedAtUtc = now
        };
    }
}
