namespace Lensora.Modules.Administration.Contracts;

public record PlatformOverviewDto(
    int TotalUsers,
    int ActiveUsers,
    int TotalStudios,
    int VerifiedStudios,
    int TotalBookings,
    int ConfirmedOrCompletedBookings,
    long GrossBookingVolumeMinorUnits,
    decimal GrossBookingVolumeMajor,
    long PlatformCommissionMinorUnits,
    decimal PlatformCommissionMajor,
    int ActiveSubscriptions,
    string Currency);

public record AdminStudioDto(
    Guid Id,
    string Name,
    string Slug,
    string Category,
    string City,
    string Country,
    bool IsVerified,
    bool IsPublished,
    bool AcceptsBookings,
    double RatingAverage,
    int ReviewCount,
    DateTime CreatedAtUtc);

public record AdminUserDto(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    bool IsActive,
    bool EmailConfirmed,
    DateTime CreatedAtUtc,
    DateTime? LastLoginAtUtc);

public record UpdateStudioVerificationRequest(bool IsVerified, string? Reason = null);

public record UpdateUserStatusRequest(bool IsActive, string? Reason = null);

public record AuditLogDto(
    Guid Id,
    Guid ActorUserId,
    string ActorEmail,
    string Action,
    string TargetEntityType,
    string TargetEntityId,
    string DetailsJson,
    DateTime CreatedAtUtc);

public record PlatformSettingDto(
    string Key,
    string Value,
    string Description,
    DateTime UpdatedAtUtc);

public record UpdatePlatformSettingRequest(string Value);
