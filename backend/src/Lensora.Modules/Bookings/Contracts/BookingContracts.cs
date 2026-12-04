namespace Lensora.Modules.Bookings.Contracts;

public record BookingFinancialsDto(
    long PackagePriceMinorUnits,
    decimal PackagePriceMajor,
    long AddOnsTotalMinorUnits,
    decimal AddOnsTotalMajor,
    long SubtotalMinorUnits,
    decimal SubtotalMajor,
    decimal CommissionRatePercentage,
    long CommissionAmountMinorUnits,
    decimal CommissionAmountMajor,
    long StudioEarningsMinorUnits,
    decimal StudioEarningsMajor,
    decimal DepositPercentage,
    long DepositRequiredMinorUnits,
    decimal DepositRequiredMajor,
    long DepositPaidMinorUnits,
    decimal DepositPaidMajor,
    long BalanceRemainingMinorUnits,
    decimal BalanceRemainingMajor,
    string Currency
);

public record BookingDto(
    Guid Id,
    string Reference,
    Guid CustomerUserId,
    Guid StudioId,
    Guid PackageId,
    string PackageName,
    DateOnly ShootDate,
    string ShootTime,
    string LocationAddress,
    string? Notes,
    string Status,
    BookingFinancialsDto Financials,
    DateTime CreatedAtUtc,
    DateTime? ConfirmedAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? CancelledAtUtc,
    string? CancellationReason,
    string Source = "Marketplace",
    string? StudioName = null,
    string? StudioSlug = null,
    string? StudioPhone = null,
    string? StudioCity = null,
    string? StudioAddress = null,
    string? CustomerName = null,
    string? CustomerEmail = null,
    string? CustomerPhone = null
);

public record CreateBookingRequest(
    Guid StudioId,
    Guid PackageId,
    DateOnly ShootDate,
    string ShootTime,
    string LocationAddress,
    List<Guid>? SelectedAddOnIds = null,
    string? Notes = null,
    string? Source = null
);

public record CreateExternalBookingRequest(
    Guid? PackageId,
    string? CustomPackageName,
    long? CustomPriceMinorUnits,
    string? Currency,
    string ClientName,
    string? ClientEmail,
    string? ClientPhone,
    DateOnly ShootDate,
    string ShootTime,
    string LocationAddress,
    long DepositPaidMinorUnits = 0,
    string? Notes = null
);

public record UpdateBookingStatusRequest(
    string Status,
    string? Reason = null
);
