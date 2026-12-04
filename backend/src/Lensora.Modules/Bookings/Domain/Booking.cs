using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Bookings.Domain;

public record BookingCreatedDomainEvent(Guid BookingId, Guid CustomerUserId, Guid StudioId, string Reference) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public record BookingConfirmedDomainEvent(Guid BookingId, Guid CustomerUserId, Guid StudioId, Money DepositPaid) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}

public class Booking : AggregateRoot<Guid>
{
    private Booking() : base(Guid.NewGuid())
    {
        Reference = string.Empty;
        PackageName = string.Empty;
        LocationAddress = string.Empty;
        PackagePrice = Money.Zero("NGN");
        AddOnsTotal = Money.Zero("NGN");
        Subtotal = Money.Zero("NGN");
        CommissionAmount = Money.Zero("NGN");
        StudioEarnings = Money.Zero("NGN");
        DepositRequired = Money.Zero("NGN");
        DepositPaid = Money.Zero("NGN");
        BalanceRemaining = Money.Zero("NGN");
        ConcurrencyVersion = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public string Reference { get; private set; }
    public Guid CustomerUserId { get; private set; }
    public Guid StudioId { get; private set; }
    public Guid PackageId { get; private set; }
    public string PackageName { get; private set; }
    public DateOnly ShootDate { get; private set; }
    public string ShootTime { get; private set; }
    public string LocationAddress { get; private set; }
    public string? Notes { get; private set; }
    public BookingStatus Status { get; private set; }
    public BookingSource Source { get; private set; }
    public string? ExternalClientName { get; private set; }
    public string? ExternalClientEmail { get; private set; }
    public string? ExternalClientPhone { get; private set; }

    // Financial breakdown (Strict 64-bit integer minor-unit Money)
    public Money PackagePrice { get; private set; }
    public Money AddOnsTotal { get; private set; }
    public Money Subtotal { get; private set; }
    public decimal CommissionRatePercentage { get; private set; }
    public Money CommissionAmount { get; private set; }
    public Money StudioEarnings { get; private set; }
    public decimal DepositPercentage { get; private set; }
    public Money DepositRequired { get; private set; }
    public Money DepositPaid { get; private set; }
    public Money BalanceRemaining { get; private set; }

    public Guid ConcurrencyVersion { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? ConfirmedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? CancellationReason { get; private set; }

    public static Booking Create(
        Guid customerUserId,
        Guid studioId,
        Guid packageId,
        string packageName,
        Money packagePrice,
        Money addOnsTotal,
        DateOnly shootDate,
        string shootTime,
        string locationAddress,
        string? notes = null,
        decimal commissionRatePercentage = 12.0m,
        decimal depositPercentage = 35.0m,
        Guid? id = null,
        BookingSource source = BookingSource.Marketplace)
    {
        if (customerUserId == Guid.Empty) throw new ArgumentException("Customer user ID is required.", nameof(customerUserId));
        if (studioId == Guid.Empty) throw new ArgumentException("Studio ID is required.", nameof(studioId));
        if (packageId == Guid.Empty) throw new ArgumentException("Package ID is required.", nameof(packageId));
        if (string.IsNullOrWhiteSpace(packageName)) throw new ArgumentException("Package name is required.", nameof(packageName));
        if (string.IsNullOrWhiteSpace(locationAddress)) throw new ArgumentException("Location address is required.", nameof(locationAddress));

        var subtotal = packagePrice + addOnsTotal;
        var commission = subtotal.Percentage(commissionRatePercentage);
        var studioEarnings = subtotal - commission;
        var depositRequired = subtotal.Percentage(depositPercentage);

        var bookingId = id ?? Guid.NewGuid();
        var reference = $"LEN-{DateTime.UtcNow:yyyyMM}-{bookingId.ToString("N")[..6].ToUpperInvariant()}";

        var booking = new Booking
        {
            Id = bookingId,
            Reference = reference,
            CustomerUserId = customerUserId,
            StudioId = studioId,
            PackageId = packageId,
            PackageName = packageName.Trim(),
            ShootDate = shootDate,
            ShootTime = shootTime?.Trim() ?? "10:00",
            LocationAddress = locationAddress.Trim(),
            Notes = notes?.Trim(),
            Status = BookingStatus.PendingPayment,
            Source = source,
            PackagePrice = packagePrice,
            AddOnsTotal = addOnsTotal,
            Subtotal = subtotal,
            CommissionRatePercentage = commissionRatePercentage,
            CommissionAmount = commission,
            StudioEarnings = studioEarnings,
            DepositPercentage = depositPercentage,
            DepositRequired = depositRequired,
            DepositPaid = Money.Zero(subtotal.Currency),
            BalanceRemaining = subtotal,
            ConcurrencyVersion = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow
        };

        booking.AddDomainEvent(new BookingCreatedDomainEvent(booking.Id, customerUserId, studioId, reference));
        return booking;
    }

    public static Booking CreateExternal(
        Guid recordedByOwnerUserId,
        Guid studioId,
        Guid packageId,
        string packageName,
        Money totalAmount,
        Money depositPaid,
        DateOnly shootDate,
        string shootTime,
        string locationAddress,
        string clientName,
        string? clientEmail = null,
        string? clientPhone = null,
        string? notes = null)
    {
        if (recordedByOwnerUserId == Guid.Empty) throw new ArgumentException("Owner user ID is required.", nameof(recordedByOwnerUserId));
        if (studioId == Guid.Empty) throw new ArgumentException("Studio ID is required.", nameof(studioId));
        if (string.IsNullOrWhiteSpace(packageName)) throw new ArgumentException("Package name is required.", nameof(packageName));
        if (string.IsNullOrWhiteSpace(clientName)) throw new ArgumentException("Client name is required.", nameof(clientName));
        if (string.IsNullOrWhiteSpace(locationAddress)) throw new ArgumentException("Location address is required.", nameof(locationAddress));

        var clampedPaidMinor = Math.Clamp(depositPaid.AmountMinorUnits, 0L, totalAmount.AmountMinorUnits);
        var paidMoney = Money.FromMinor(clampedPaidMinor, totalAmount.Currency);
        var remainingMoney = Money.FromMinor(totalAmount.AmountMinorUnits - clampedPaidMinor, totalAmount.Currency);
        var bookingId = Guid.NewGuid();
        var reference = $"EXT-{DateTime.UtcNow:yyyyMM}-{bookingId.ToString("N")[..6].ToUpperInvariant()}";

        return new Booking
        {
            Id = bookingId,
            Reference = reference,
            CustomerUserId = recordedByOwnerUserId,
            StudioId = studioId,
            PackageId = packageId == Guid.Empty ? bookingId : packageId,
            PackageName = packageName.Trim(),
            ShootDate = shootDate,
            ShootTime = shootTime?.Trim() ?? "10:00",
            LocationAddress = locationAddress.Trim(),
            Notes = notes?.Trim(),
            Status = BookingStatus.Confirmed,
            Source = BookingSource.External,
            ExternalClientName = clientName.Trim(),
            ExternalClientEmail = string.IsNullOrWhiteSpace(clientEmail) ? null : clientEmail.Trim(),
            ExternalClientPhone = string.IsNullOrWhiteSpace(clientPhone) ? null : clientPhone.Trim(),
            PackagePrice = totalAmount,
            AddOnsTotal = Money.Zero(totalAmount.Currency),
            Subtotal = totalAmount,
            CommissionRatePercentage = 0m,
            CommissionAmount = Money.Zero(totalAmount.Currency),
            StudioEarnings = totalAmount,
            DepositPercentage = totalAmount.AmountMinorUnits > 0
                ? Math.Round((decimal)clampedPaidMinor / totalAmount.AmountMinorUnits * 100m, 2)
                : 0m,
            DepositRequired = paidMoney,
            DepositPaid = paidMoney,
            BalanceRemaining = remainingMoney,
            ConcurrencyVersion = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow,
            ConfirmedAtUtc = DateTime.UtcNow
        };
    }

    public void ConfirmPayment(Money depositPaid, string paymentReference)
    {
        if (Status != BookingStatus.PendingPayment && Status != BookingStatus.Draft)
            throw new InvalidOperationException($"Cannot confirm payment for booking in '{Status}' status.");

        DepositPaid = DepositPaid + depositPaid;
        var remainingMinor = Math.Max(0L, Subtotal.AmountMinorUnits - DepositPaid.AmountMinorUnits);
        BalanceRemaining = Money.FromMinor(remainingMinor, Subtotal.Currency);
        Status = BookingStatus.Confirmed;
        ConfirmedAtUtc = DateTime.UtcNow;
        ConcurrencyVersion = Guid.NewGuid();

        AddDomainEvent(new BookingConfirmedDomainEvent(Id, CustomerUserId, StudioId, depositPaid));
    }

    public void PayBalance(Money paymentAmount, string paymentReference)
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Cannot settle balance for a cancelled booking.");
        if (Status == BookingStatus.PendingPayment || Status == BookingStatus.Draft)
        {
            ConfirmPayment(paymentAmount, paymentReference);
            return;
        }
        if (paymentAmount.AmountMinorUnits <= 0)
            throw new ArgumentException("Payment amount must be positive.", nameof(paymentAmount));
        if (BalanceRemaining.AmountMinorUnits <= 0)
            throw new InvalidOperationException("Booking balance is already settled.");

        DepositPaid = DepositPaid + paymentAmount;
        var remainingMinor = Math.Max(0L, Subtotal.AmountMinorUnits - DepositPaid.AmountMinorUnits);
        BalanceRemaining = Money.FromMinor(remainingMinor, Subtotal.Currency);
        ConcurrencyVersion = Guid.NewGuid();
    }

    public void TransitionTo(BookingStatus newStatus)
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Cancelled booking cannot be updated.");

        Status = newStatus;
        if (newStatus == BookingStatus.Completed)
        {
            CompletedAtUtc = DateTime.UtcNow;
        }
        ConcurrencyVersion = Guid.NewGuid();
    }

    public void Cancel(string reason, Guid cancelledByUserId)
    {
        if (Status == BookingStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed booking.");

        Status = BookingStatus.Cancelled;
        CancellationReason = reason;
        CancelledAtUtc = DateTime.UtcNow;
        ConcurrencyVersion = Guid.NewGuid();
    }
}
