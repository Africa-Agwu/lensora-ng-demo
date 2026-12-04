using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Administration.Domain;

public class AuditLog : Entity<Guid>
{
    private AuditLog() { } // EF Core

    public Guid ActorUserId { get; private set; }
    public string ActorEmail { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string TargetEntityType { get; private set; } = string.Empty;
    public string TargetEntityId { get; private set; } = string.Empty;
    public string DetailsJson { get; private set; } = "{}";
    public DateTime CreatedAtUtc { get; private set; }

    public static AuditLog Record(
        Guid actorUserId,
        string actorEmail,
        string action,
        string targetEntityType,
        string targetEntityId,
        string detailsJson = "{}",
        DateTime? nowUtc = null)
    {
        return new AuditLog
        {
            Id = Guid.NewGuid(),
            ActorUserId = actorUserId,
            ActorEmail = actorEmail.Trim(),
            Action = action.Trim(),
            TargetEntityType = targetEntityType.Trim(),
            TargetEntityId = targetEntityId.Trim(),
            DetailsJson = string.IsNullOrWhiteSpace(detailsJson) ? "{}" : detailsJson,
            CreatedAtUtc = nowUtc ?? DateTime.UtcNow
        };
    }
}
