namespace Lensora.SharedKernel.Primitives;

public interface IUserContext
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    Guid? StudioId { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
