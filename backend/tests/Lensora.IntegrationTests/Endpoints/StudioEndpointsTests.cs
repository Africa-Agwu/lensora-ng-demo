using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Features.Login;
using Lensora.Modules.Identity.Features.Register;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Features.Seed;

namespace Lensora.IntegrationTests.Endpoints;

public class StudioEndpointsTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public StudioEndpointsTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetStudioBySlug_WithExistingSeededSlug_ReturnsStudioDto()
    {
        // Act
        var response = await _client.GetAsync("/api/studios/adevisuals");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var studio = await response.Content.ReadFromJsonAsync<StudioDto>();
        studio.Should().NotBeNull();
        studio!.Name.Should().Be("Ade Visuals");
        studio.Slug.Should().Be("adevisuals");
        studio.City.Should().Be("Lagos");
        studio.IsVerified.Should().BeTrue();
        studio.BookingUrl.Should().Be("/studio/adevisuals");
    }

    [Fact]
    public async Task GetStudioBySlug_WithNonExistentSlug_Returns404NotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/studios/nonexistent-studio-xyz");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound, because: $"Response content was: {content}");
    }

    [Fact]
    public async Task GetMyStudio_WhenAuthenticatedAsCreative_ReturnsStudio()
    {
        // Arrange - login as creative
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("creative@lensora.com", "Password123!"));
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act
        var response = await _client.GetAsync("/api/studios/my");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var studio = await response.Content.ReadFromJsonAsync<StudioDto>();
        studio.Should().NotBeNull();
        studio!.Slug.Should().Be("adevisuals");
        studio.City.Should().Be("Lagos");
    }

    [Fact]
    public async Task UpdateStudio_WhenAuthenticatedAsOwner_UpdatesProfile()
    {
        // Arrange - login as creative
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("creative@lensora.com", "Password123!"));
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updateRequest = new UpdateStudioRequest(
            Name: "Ade Visuals Studios",
            Tagline: "Updated Tagline for Premier African Visuals",
            Bio: "Updated Bio detailing 10 years of visual excellence.",
            Category: "Weddings & Portraits",
            City: "Lagos",
            State: "Lagos",
            Country: "Nigeria",
            Address: "14 Victoria Island Boulevard, Lagos",
            ContactPhone: "+234 802 987 6543",
            InstagramHandle: "@adevisuals",
            ProfileImageUrl: null,
            CoverImageUrl: null,
            AcceptsBookings: true
        );

        // Act
        var response = await _client.PutAsJsonAsync($"/api/studios/{StudioSeedService.DemoStudioId}", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<StudioDto>();
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Ade Visuals Studios");
        updated.Tagline.Should().Be("Updated Tagline for Premier African Visuals");
        updated.InstagramHandle.Should().Be("@adevisuals");
    }

    [Fact]
    public async Task Register_AsStudioOwner_AutoProvisionsStudio()
    {
        // Arrange
        var uniqueEmail = $"owner_{Guid.NewGuid():N}@lensora.test";
        var registerRequest = new RegisterRequest(
            Email: uniqueEmail,
            Password: "SecurePassword123!",
            FirstName: "Kola",
            LastName: "Dada",
            Role: "StudioOwner",
            StudioName: "Kola Dada Films"
        );

        // Act
        var regResponse = await _client.PostAsJsonAsync("/api/auth/register", registerRequest);
        regResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Act - check if studio was provisioned by slug
        var studioResponse = await _client.GetAsync("/api/studios/kola-dada-films");
        var studioContent = await studioResponse.Content.ReadAsStringAsync();

        // Assert
        studioResponse.StatusCode.Should().Be(HttpStatusCode.OK, because: $"Response was: {studioContent}");
        var studio = await studioResponse.Content.ReadFromJsonAsync<StudioDto>();
        studio.Should().NotBeNull();
        studio!.Name.Should().Be("Kola Dada Films");
        studio.Slug.Should().Be("kola-dada-films");
    }
}
