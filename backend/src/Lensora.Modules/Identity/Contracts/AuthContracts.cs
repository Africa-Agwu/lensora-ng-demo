namespace Lensora.Modules.Identity.Contracts;

public record AuthUserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    string Role,
    string? PhoneNumber,
    string? AvatarUrl,
    Guid? StudioId = null,
    string? StudioSlug = null
);

public record AuthResponse(
    bool Success,
    string Message,
    AuthUserDto? User = null
);
