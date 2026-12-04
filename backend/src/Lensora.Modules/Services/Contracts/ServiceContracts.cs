namespace Lensora.Modules.Services.Contracts;

public record ServiceAddOnDto(
    Guid Id,
    Guid PackageId,
    string Name,
    string Description,
    long PriceMinorUnits,
    decimal PriceMajor,
    string Currency
);

public record ServicePackageDto(
    Guid Id,
    Guid StudioId,
    string Name,
    string Tagline,
    long PriceMinorUnits,
    decimal PriceMajor,
    string Currency,
    int DurationHours,
    int TurnaroundDays,
    IReadOnlyList<string> Deliverables,
    bool IsPopular,
    IReadOnlyList<ServiceAddOnDto> AddOns
);

public record CreatePackageRequest(
    Guid StudioId,
    string Name,
    string Tagline,
    long PriceMinorUnits,
    string Currency,
    int DurationHours,
    int TurnaroundDays,
    List<string> Deliverables,
    bool IsPopular = false
);

public record UpdatePackageRequest(
    string Name,
    string Tagline,
    long PriceMinorUnits,
    string Currency,
    int DurationHours,
    int TurnaroundDays,
    List<string> Deliverables,
    bool IsPopular,
    bool IsActive
);
