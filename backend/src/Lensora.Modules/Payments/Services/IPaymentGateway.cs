using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Payments.Services;

public record PaymentInitResult(
    bool Success,
    string Reference,
    string CheckoutUrl,
    string? ErrorMessage = null
);

public record PaymentVerifyResult(
    bool Success,
    string Reference,
    Money Amount,
    string? GatewayTransactionId = null,
    string? ErrorMessage = null
);

public interface IPaymentGateway
{
    Task<PaymentInitResult> InitializePaymentAsync(
        Guid bookingId,
        Money amount,
        string customerEmail,
        string callbackUrl,
        CancellationToken cancellationToken = default);

    Task<PaymentVerifyResult> VerifyPaymentAsync(
        string reference,
        CancellationToken cancellationToken = default);
}
