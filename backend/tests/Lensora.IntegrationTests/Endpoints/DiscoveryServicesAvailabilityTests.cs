using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Availability.Contracts;
using Lensora.Modules.Discovery.Contracts;
using Lensora.Modules.Services.Contracts;
using Lensora.Modules.Services.Features.Seed;
using Lensora.Modules.Studios.Features.Seed;

namespace Lensora.IntegrationTests.Endpoints;

public class DiscoveryServicesAvailabilityTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public DiscoveryServicesAvailabilityTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetStudioPackages_ReturnsSeededPackagesForAdeVisuals()
    {
        // Act
        var response = await _client.GetAsync($"/api/studios/{StudioSeedService.DemoStudioId}/packages");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var packages = await response.Content.ReadFromJsonAsync<List<ServicePackageDto>>();
        packages.Should().NotBeNull();
        packages!.Count.Should().BeGreaterThanOrEqualTo(3);

        var weddingPackage = packages!.FirstOrDefault(p => p.Name.Contains("Heritage Wedding"));
        weddingPackage.Should().NotBeNull();
        weddingPackage!.PriceMinorUnits.Should().Be(75_000_000); // ₦750,000
        weddingPackage.PriceMajor.Should().Be(750000m);
        weddingPackage.IsPopular.Should().BeTrue();
        weddingPackage.AddOns.Should().HaveCount(3);
        weddingPackage.Deliverables.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetPackageById_ReturnsSpecificPackage()
    {
        // Act
        var response = await _client.GetAsync($"/api/packages/{ServicesSeedService.DemoPackageHeritageWeddingId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var package = await response.Content.ReadFromJsonAsync<ServicePackageDto>();
        package.Should().NotBeNull();
        package!.Id.Should().Be(ServicesSeedService.DemoPackageHeritageWeddingId);
        package.Name.Should().Be("Heritage Wedding Collection");
        package.DurationHours.Should().Be(10);
    }

    [Fact]
    public async Task CreatePackage_PersistsNewPackage()
    {
        // Arrange
        var request = new CreatePackageRequest(
            StudioId: StudioSeedService.DemoStudioId,
            Name: "Mini Portrait Session",
            Tagline: "Quick 45-minute headshot and portrait session.",
            PriceMinorUnits: 8_000_000, // ₦80,000
            Currency: "NGN",
            DurationHours: 1,
            TurnaroundDays: 2,
            Deliverables: new List<string> { "5 Retouched Headshots", "High Resolution Download" },
            IsPopular: false
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/packages", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<ServicePackageDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be("Mini Portrait Session");
        created.PriceMinorUnits.Should().Be(8_000_000);
    }

    [Fact]
    public async Task GetStudioAvailability_ReturnsAvailableTimeSlots()
    {
        // Act
        var response = await _client.GetAsync($"/api/studios/{StudioSeedService.DemoStudioId}/availability");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var availability = await response.Content.ReadFromJsonAsync<StudioAvailabilityResponse>();
        availability.Should().NotBeNull();
        availability!.StudioId.Should().Be(StudioSeedService.DemoStudioId);
        availability.Days.Count.Should().BeGreaterThanOrEqualTo(14);

        // Monday should be open with slots
        var monday = availability.Days.FirstOrDefault(d => d.Date.DayOfWeek == DayOfWeek.Monday);
        if (monday != null)
        {
            monday.IsOpen.Should().BeTrue();
            monday.Slots.Should().NotBeEmpty();
        }

        // Sunday should be closed
        var sunday = availability.Days.FirstOrDefault(d => d.Date.DayOfWeek == DayOfWeek.Sunday);
        if (sunday != null)
        {
            sunday.IsOpen.Should().BeFalse();
        }
    }

    [Fact]
    public async Task SearchCreatives_ReturnsPagedStudioResults()
    {
        // Act
        var response = await _client.GetAsync("/api/discovery/creatives?city=Lagos");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<CreativeCardDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();

        var ade = result.Items.FirstOrDefault(c => c.Slug == "adevisuals");
        ade.Should().NotBeNull();
        ade!.Name.Should().StartWith("Ade Visuals");
        ade.Slug.Should().Be("adevisuals");
        ade.City.Should().Be("Lagos");
        ade.StartingPriceMinorUnits.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetFeaturedCreatives_ReturnsVerifiedCreatives()
    {
        // Act
        var response = await _client.GetAsync("/api/discovery/featured");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<CreativeCardDto>>();
        result.Should().NotBeNull();
        result!.Items.Should().NotBeEmpty();
        result.Items.All(i => i.IsVerified).Should().BeTrue();
    }
}
