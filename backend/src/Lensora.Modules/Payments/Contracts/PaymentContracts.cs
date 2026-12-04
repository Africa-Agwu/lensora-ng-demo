namespace Lensora.Modules.Payments.Contracts;

public record InitializePaymentRequest(
    Guid BookingId,
    string CallbackUrl
);

public record InitializePaymentResponse(
    bool Success,
    string Reference,
    string CheckoutUrl,
    long AmountMinorUnits,
    decimal AmountMajor,
    string Currency
);

public record VerifyPaymentRequest(
    string Reference
);

public record VerifyPaymentResponse(
    bool Success,
    string Reference,
    string Status,
    Guid BookingId,
    long AmountMinorUnits,
    decimal AmountMajor,
    string Currency
);

public record BookingSourceBreakdownDto(
    string Source,
    int BookingsCount,
    long GrossMinorUnits,
    decimal GrossMajor,
    long NetStudioEarningsMinorUnits,
    decimal NetStudioEarningsMajor
);

public record StudioTransactionDto(
    Guid Id,
    Guid BookingId,
    string BookingReference,
    string PackageName,
    string ClientName,
    string Reference,
    string Purpose,
    string Status,
    long AmountMinorUnits,
    decimal AmountMajor,
    string Currency,
    DateTime CreatedAtUtc,
    DateTime? PaidAtUtc
);

public record StudioEarningsSummaryDto(
    Guid StudioId,
    string StudioName,
    string Currency,
    string CurrentPlanCode,
    string CurrentPlanName,
    decimal CurrentCommissionRatePercent,
    long TotalGrossMinorUnits,
    decimal TotalGrossMajor,
    long NetStudioEarningsMinorUnits,
    decimal NetStudioEarningsMajor,
    long PlatformCommissionMinorUnits,
    decimal PlatformCommissionMajor,
    long CollectedFromClientsMinorUnits,
    decimal CollectedFromClientsMajor,
    long PendingClientBalancesMinorUnits,
    decimal PendingClientBalancesMajor,
    int AwaitingDepositCount,
    int ActiveBookingsCount,
    int CompletedBookingsCount,
    IReadOnlyList<BookingSourceBreakdownDto> Attribution,
    IReadOnlyList<StudioTransactionDto> Transactions
);
