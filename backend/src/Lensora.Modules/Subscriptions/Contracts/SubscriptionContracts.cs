namespace Lensora.Modules.Subscriptions.Contracts;

public record SubscriptionPlanDto(
    Guid Id,
    string Code,
    string Name,
    string Description,
    long MonthlyPriceMinorUnits,
    decimal MonthlyPriceMajor,
    long AnnualPriceMinorUnits,
    decimal AnnualPriceMajor,
    string Currency,
    decimal CommissionRatePercent,
    int MaxPackages,
    int MaxTeamMembers,
    int MaxGalleryStorageGb,
    bool ExternalBookingsEnabled,
    bool AnalyticsEnabled);

public record SubscriptionInvoiceDto(
    Guid Id,
    string InvoiceNumber,
    long AmountMinorUnits,
    decimal AmountMajor,
    string Currency,
    string Status,
    DateTime PeriodStartUtc,
    DateTime PeriodEndUtc,
    DateTime? PaidAtUtc,
    string? PaymentReference);

public record StudioSubscriptionDto(
    Guid Id,
    Guid StudioId,
    string PlanCode,
    string PlanName,
    string Status,
    string BillingInterval,
    DateTime CurrentPeriodStartUtc,
    DateTime CurrentPeriodEndUtc,
    bool CancelAtPeriodEnd,
    decimal CommissionRatePercent,
    int MaxPackages,
    int MaxTeamMembers,
    int MaxGalleryStorageGb,
    bool ExternalBookingsEnabled,
    bool AnalyticsEnabled,
    IReadOnlyList<SubscriptionInvoiceDto> RecentInvoices);

public record SubscribeStudioRequest(
    string PlanCode,
    string BillingInterval = "Monthly",
    string? PaymentReference = null);

public record CancelSubscriptionRequest(
    bool Immediate = false);
