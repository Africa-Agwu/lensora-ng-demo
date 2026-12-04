using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Services.Domain;

public class ServicePackage : AggregateRoot<Guid>
{
    private readonly List<ServiceAddOn> _addOns = new();

    private ServicePackage() : base(Guid.NewGuid())
    {
        Name = string.Empty;
        Tagline = string.Empty;
        DeliverablesJson = "[]";
        Price = Money.Zero("NGN");
        DurationHours = 1;
        TurnaroundDays = 7;
        IsPopular = false;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid StudioId { get; private set; }
    public string Name { get; private set; }
    public string Tagline { get; private set; }
    public Money Price { get; private set; }
    public int DurationHours { get; private set; }
    public int TurnaroundDays { get; private set; }
    public string DeliverablesJson { get; private set; }
    public bool IsPopular { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<ServiceAddOn> AddOns => _addOns.AsReadOnly();

    public static ServicePackage Create(
        Guid studioId,
        string name,
        string tagline,
        Money price,
        int durationHours,
        int turnaroundDays,
        IEnumerable<string> deliverables,
        bool isPopular = false,
        Guid? id = null)
    {
        if (studioId == Guid.Empty) throw new ArgumentException("Studio ID cannot be empty.", nameof(studioId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Package name is required.", nameof(name));
        if (durationHours <= 0) throw new ArgumentOutOfRangeException(nameof(durationHours), "Duration must be greater than 0.");
        if (turnaroundDays <= 0) throw new ArgumentOutOfRangeException(nameof(turnaroundDays), "Turnaround days must be greater than 0.");

        var deliverablesList = deliverables?.ToList() ?? new List<string>();
        var json = System.Text.Json.JsonSerializer.Serialize(deliverablesList);

        return new ServicePackage
        {
            Id = id ?? Guid.NewGuid(),
            StudioId = studioId,
            Name = name.Trim(),
            Tagline = tagline.Trim(),
            Price = price,
            DurationHours = durationHours,
            TurnaroundDays = turnaroundDays,
            DeliverablesJson = json,
            IsPopular = isPopular,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(
        string name,
        string tagline,
        Money price,
        int durationHours,
        int turnaroundDays,
        IEnumerable<string> deliverables,
        bool isPopular,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Package name is required.", nameof(name));
        if (durationHours <= 0) throw new ArgumentOutOfRangeException(nameof(durationHours), "Duration must be greater than 0.");
        if (turnaroundDays <= 0) throw new ArgumentOutOfRangeException(nameof(turnaroundDays), "Turnaround days must be greater than 0.");

        var deliverablesList = deliverables?.ToList() ?? new List<string>();

        Name = name.Trim();
        Tagline = tagline.Trim();
        Price = price;
        DurationHours = durationHours;
        TurnaroundDays = turnaroundDays;
        DeliverablesJson = System.Text.Json.JsonSerializer.Serialize(deliverablesList);
        IsPopular = isPopular;
        IsActive = isActive;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void AddAddOn(ServiceAddOn addOn)
    {
        _addOns.Add(addOn);
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
