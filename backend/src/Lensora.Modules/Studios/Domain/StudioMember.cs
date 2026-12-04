using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Studios.Domain;

public class StudioMember : Entity<Guid>
{
    private StudioMember() : base(Guid.NewGuid())
    {
        Role = StudioMemberRole.Staff;
        JoinedAtUtc = DateTime.UtcNow;
    }

    public Guid StudioId { get; private set; }
    public Guid UserId { get; private set; }
    public string Role { get; private set; }
    public DateTime JoinedAtUtc { get; private set; }

    public static StudioMember Create(Guid studioId, Guid userId, string role)
    {
        if (studioId == Guid.Empty) throw new ArgumentException("StudioId cannot be empty.", nameof(studioId));
        if (userId == Guid.Empty) throw new ArgumentException("UserId cannot be empty.", nameof(userId));
        if (!StudioMemberRole.IsValid(role)) throw new ArgumentException($"Invalid studio member role: {role}", nameof(role));

        return new StudioMember
        {
            Id = Guid.NewGuid(),
            StudioId = studioId,
            UserId = userId,
            Role = role,
            JoinedAtUtc = DateTime.UtcNow
        };
    }

    public void ChangeRole(string newRole)
    {
        if (!StudioMemberRole.IsValid(newRole)) throw new ArgumentException($"Invalid studio member role: {newRole}", nameof(newRole));
        Role = newRole;
    }
}
