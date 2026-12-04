namespace Lensora.Modules.Identity.Contracts;

public record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string Role,
    string FirstName,
    string LastName,
    string? StudioName
);
