using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Administration.Domain;

public class PlatformSetting : Entity<Guid>
{
    private PlatformSetting() { } // EF Core

    public string Key { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Guid? UpdatedByUserId { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public static PlatformSetting Create(string key, string value, string description, Guid? updatedBy = null, DateTime? nowUtc = null)
    {
        return new PlatformSetting
        {
            Id = Guid.NewGuid(),
            Key = key.Trim(),
            Value = value.Trim(),
            Description = description.Trim(),
            UpdatedByUserId = updatedBy,
            UpdatedAtUtc = nowUtc ?? DateTime.UtcNow
        };
    }

    public void UpdateValue(string value, Guid updatedBy, DateTime? nowUtc = null)
    {
        Value = value.Trim();
        UpdatedByUserId = updatedBy;
        UpdatedAtUtc = nowUtc ?? DateTime.UtcNow;
    }
}
