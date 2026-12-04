using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Payments.Domain;

public class PaymentTransaction : AggregateRoot<Guid>
{
    private PaymentTransaction() : base(Guid.NewGuid())
    {
        Reference = string.Empty;
        Amount = Money.Zero("NGN");
        Gateway = PaymentGatewayType.Paystack;
        Status = PaymentStatus.Initiated;
        Purpose = PaymentPurpose.Deposit;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid BookingId { get; private set; }
    public string Reference { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public PaymentGatewayType Gateway { get; private set; }
    public PaymentPurpose Purpose { get; private set; }
    public string? GatewayTransactionId { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static PaymentTransaction Create(
        Guid bookingId,
        Money amount,
        string reference,
        PaymentGatewayType gateway = PaymentGatewayType.Paystack,
        Guid? id = null,
        PaymentPurpose purpose = PaymentPurpose.Deposit)
    {
        if (bookingId == Guid.Empty) throw new ArgumentException("Booking ID is required.", nameof(bookingId));
        if (string.IsNullOrWhiteSpace(reference)) throw new ArgumentException("Reference is required.", nameof(reference));

        return new PaymentTransaction
        {
            Id = id ?? Guid.NewGuid(),
            BookingId = bookingId,
            Amount = amount,
            Reference = reference.Trim(),
            Status = PaymentStatus.Initiated,
            Gateway = gateway,
            Purpose = purpose,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void MarkSuccessful(string? gatewayTransactionId)
    {
        Status = PaymentStatus.Successful;
        GatewayTransactionId = gatewayTransactionId;
        PaidAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed()
    {
        Status = PaymentStatus.Failed;
    }
}
