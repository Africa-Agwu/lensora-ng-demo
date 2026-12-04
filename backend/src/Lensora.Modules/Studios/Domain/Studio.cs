using System.Text.RegularExpressions;
using Lensora.SharedKernel.Primitives;

namespace Lensora.Modules.Studios.Domain;

public class Studio : AggregateRoot<Guid>
{
    private Studio() : base(Guid.NewGuid())
    {
        Name = string.Empty;
        Slug = string.Empty;
        Tagline = string.Empty;
        Bio = string.Empty;
        Category = "General";
        City = "Lagos";
        State = "Lagos";
        Country = "Nigeria";
        Address = string.Empty;
        ContactPhone = string.Empty;
        ContactEmail = string.Empty;
        ProfileImageUrl = string.Empty;
        CoverImageUrl = string.Empty;
        CommissionRatePercentage = 12.0m;
        CreatedAtUtc = DateTime.UtcNow;
        AcceptsBookings = true;
        IsPublished = true;
    }

    public Guid OwnerUserId { get; private set; }
    public string Name { get; private set; }
    public string Slug { get; private set; }
    public string Tagline { get; private set; }
    public string Bio { get; private set; }
    public string Category { get; private set; }
    public string City { get; private set; }
    public string State { get; private set; }
    public string Country { get; private set; }
    public string Address { get; private set; }
    public string ContactPhone { get; private set; }
    public string ContactEmail { get; private set; }
    public string? InstagramHandle { get; private set; }
    public string ProfileImageUrl { get; private set; }
    public string CoverImageUrl { get; private set; }
    public bool IsVerified { get; private set; }
    public DateTime? VerifiedAtUtc { get; private set; }
    public bool IsPublished { get; private set; }
    public bool AcceptsBookings { get; private set; }
    public decimal CommissionRatePercentage { get; private set; }
    public double RatingAverage { get; private set; }
    public int ReviewCount { get; private set; }
    public int CompletedShootsCount { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public static Studio Create(
        Guid ownerUserId,
        string name,
        string? slug = null,
        string? tagline = null,
        string? bio = null,
        string category = "Weddings & Portraits",
        string city = "Lagos",
        string state = "Lagos",
        string country = "Nigeria",
        string? address = null,
        string? contactPhone = null,
        string? contactEmail = null,
        string? profileImageUrl = null,
        string? coverImageUrl = null,
        Guid? id = null)
    {
        if (ownerUserId == Guid.Empty)
            throw new ArgumentException("Owner user ID cannot be empty.", nameof(ownerUserId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Studio name is required.", nameof(name));

        var cleanSlug = string.IsNullOrWhiteSpace(slug) ? GenerateSlug(name) : NormalizeSlug(slug);

        return new Studio
        {
            Id = id ?? Guid.NewGuid(),
            OwnerUserId = ownerUserId,
            Name = name.Trim(),
            Slug = cleanSlug,
            Tagline = tagline?.Trim() ?? string.Empty,
            Bio = bio?.Trim() ?? string.Empty,
            Category = category.Trim(),
            City = city.Trim(),
            State = state.Trim(),
            Country = country.Trim(),
            Address = address?.Trim() ?? string.Empty,
            ContactPhone = contactPhone?.Trim() ?? string.Empty,
            ContactEmail = contactEmail?.Trim() ?? string.Empty,
            ProfileImageUrl = profileImageUrl?.Trim() ?? string.Empty,
            CoverImageUrl = coverImageUrl?.Trim() ?? string.Empty,
            IsVerified = false,
            IsPublished = true,
            AcceptsBookings = true,
            CommissionRatePercentage = 12.0m,
            RatingAverage = 5.0,
            ReviewCount = 0,
            CompletedShootsCount = 0,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void UpdateProfile(
        string name,
        string tagline,
        string bio,
        string category,
        string city,
        string state,
        string country,
        string address,
        string contactPhone,
        string? instagramHandle,
        string? profileImageUrl,
        string? coverImageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Studio name is required.", nameof(name));

        Name = name.Trim();
        Tagline = tagline.Trim();
        Bio = bio.Trim();
        Category = category.Trim();
        City = city.Trim();
        State = state.Trim();
        Country = country.Trim();
        Address = address.Trim();
        ContactPhone = contactPhone.Trim();
        InstagramHandle = instagramHandle?.Trim();
        if (!string.IsNullOrWhiteSpace(profileImageUrl)) ProfileImageUrl = profileImageUrl.Trim();
        if (!string.IsNullOrWhiteSpace(coverImageUrl)) CoverImageUrl = coverImageUrl.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetAcceptingBookings(bool accepts)
    {
        AcceptsBookings = accepts;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetPublished(bool isPublished)
    {
        IsPublished = isPublished;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Verify()
    {
        IsVerified = true;
        VerifiedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Unverify()
    {
        IsVerified = false;
        VerifiedAtUtc = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateRatingStats(double newAverage, int reviewCount)
    {
        RatingAverage = Math.Clamp(newAverage, 1.0, 5.0);
        ReviewCount = Math.Max(0, reviewCount);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void IncrementCompletedShoots()
    {
        CompletedShootsCount++;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public static string GenerateSlug(string name)
    {
        var lower = name.ToLowerInvariant();
        var alphanumeric = Regex.Replace(lower, @"[^a-z0-9\s-]", "");
        var singleSpace = Regex.Replace(alphanumeric, @"\s+", "-").Trim('-');
        return string.IsNullOrEmpty(singleSpace) ? "studio-" + Guid.NewGuid().ToString("N")[..8] : singleSpace;
    }

    public static string NormalizeSlug(string slug)
    {
        var lower = slug.ToLowerInvariant();
        return Regex.Replace(lower, @"[^a-z0-9-]", "").Trim('-');
    }
}
