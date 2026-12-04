using Lensora.SharedKernel.Primitives;
using Lensora.SharedKernel.ValueObjects;

namespace Lensora.Modules.Services.Domain;

public class ServiceAddOn : Entity<Guid>
{
    private ServiceAddOn() : base(Guid.NewGuid())
    {
        Name = string.Empty;
        Description = string.Empty;
        Price = Money.Zero("NGN");
        IsActive = true;
    }

    public Guid PackageId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public bool IsActive { get; private set; }

    public static ServiceAddOn Create(
        Guid packageId,
        string name,
        string description,
        Money price,
        Guid? id = null)
    {
        if (packageId == Guid.Empty) throw new ArgumentException("Package ID cannot be empty.", nameof(packageId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Add-on name is required.", nameof(name));

        return new ServiceAddOn
        {
            Id = id ?? Guid.NewGuid(),
            PackageId = packageId,
            Name = name.Trim(),
            Description = description.Trim(),
            Price = price,
            IsActive = true
        };
    }

    public void Update(string name, string description, Money price, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Add-on name is required.", nameof(name));
        Name = name.Trim();
        Description = description.Trim();
        Price = price;
        IsActive = isActive;
    }
}
