using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;

namespace Lensora.IntegrationTests.Endpoints;

public class FrontendCompatibilityTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public FrontendCompatibilityTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetState_ReturnsInitialStateAndSetsSessionCookie()
    {
        // Act
        var response = await _client.GetAsync("/api/state");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        var node = JsonNode.Parse(content);
        node.Should().NotBeNull();

        var creatives = node!["creatives"]?.AsArray();
        creatives.Should().NotBeNull();
        creatives!.Count.Should().BeGreaterThan(0);

        var currentUser = node["currentUser"];
        currentUser.Should().NotBeNull();
        currentUser!["role"]?.ToString().Should().Be("client");

        // Verify lensora_session cookie was issued
        response.Headers.TryGetValues("Set-Cookie", out var cookies).Should().BeTrue();
        cookies.Should().Contain(c => c.Contains("lensora_session"));
    }

    [Fact]
    public async Task SwitchRole_ToCreative_UpdatesCurrentUser()
    {
        // 1. Initial state request to obtain session
        var initResponse = await _client.GetAsync("/api/state");
        initResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Switch role to creative
        var roleResponse = await _client.PostAsJsonAsync("/api/role", new { role = "creative" });
        roleResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await roleResponse.Content.ReadAsStringAsync();
        var node = JsonNode.Parse(content);
        node.Should().NotBeNull();
        node!["state"]?["currentUser"]?["role"]?.ToString().Should().Be("creative");
    }

    [Fact]
    public async Task FrontendBookingWorkflow_ValidatesAndCalculates35PercentDeposit()
    {
        // 1. Ensure client role
        await _client.PostAsJsonAsync("/api/role", new { role = "client" });

        // Get initial state to find a valid creative and package
        var stateResponse = await _client.GetAsync("/api/state");
        var state = JsonNode.Parse(await stateResponse.Content.ReadAsStringAsync())!;
        var creative = state["creatives"]![0]!;
        var creativeId = creative["id"]!.ToString();
        var package = creative["packages"]![0]!;
        var packageId = package["id"]!.ToString();
        long packagePrice = package["price"]!.GetValue<long>();

        // 2. Invalid phone should return 400
        var invalidBooking = new
        {
            creativeId,
            packageId,
            shootDate = "2099-06-15",
            address = "14 Victoria Island, Lagos",
            creativeBrief = "Natural light wedding portraiture",
            clientName = "Ada Johnson",
            clientEmail = "ada@example.test",
            clientPhone = "invalid-phone"
        };
        var badResponse = await _client.PostAsJsonAsync("/api/bookings", invalidBooking);
        badResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // 3. Valid booking should succeed and return 35% deposit
        var validBooking = new
        {
            creativeId,
            packageId,
            shootDate = "2099-06-15",
            address = "14 Victoria Island, Lagos",
            creativeBrief = "Natural light wedding portraiture",
            clientName = "Ada Johnson",
            clientEmail = "ada@example.test",
            clientPhone = "+2348012345678"
        };
        var goodResponse = await _client.PostAsJsonAsync("/api/bookings", validBooking);
        goodResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var resultJson = JsonNode.Parse(await goodResponse.Content.ReadAsStringAsync())!;
        var booking = resultJson["result"]!;
        booking["creativeId"]!.ToString().Should().Be(creativeId);
        long expectedDeposit = (long)Math.Round(packagePrice * 0.35);
        booking["pricing"]!["depositPaid"]!.GetValue<long>().Should().Be(expectedDeposit);

        // 4. Double booking on same date should return 409 Conflict
        var conflictResponse = await _client.PostAsJsonAsync("/api/bookings", validBooking);
        conflictResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task StatusTransitions_DeliversGalleryAndAllowsFavoriteAndReview()
    {
        // 1. Create a booking
        await _client.PostAsJsonAsync("/api/role", new { role = "client" });
        var stateResponse = await _client.GetAsync("/api/state");
        var state = JsonNode.Parse(await stateResponse.Content.ReadAsStringAsync())!;
        var creative = state["creatives"]![0]!;
        var creativeId = creative["id"]!.ToString();
        var packageId = creative["packages"]![0]!["id"]!.ToString();

        var bookingReq = new
        {
            creativeId,
            packageId,
            shootDate = "2099-08-10",
            address = "Lekki Phase 1, Lagos",
            creativeBrief = "Fashion lookbook",
            clientName = "Ada Johnson",
            clientEmail = "ada@example.test",
            clientPhone = "+2348098765432"
        };
        var createRes = await _client.PostAsJsonAsync("/api/bookings", bookingReq);
        createRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdBooking = JsonNode.Parse(await createRes.Content.ReadAsStringAsync())!["result"]!;
        var bookingId = createdBooking["id"]!.ToString();

        // 2. Switch to creative view and advance status
        await _client.PostAsJsonAsync("/api/role", new { role = "creative", creativeId });

        var status1 = await _client.PostAsJsonAsync("/api/status", new { bookingId, status = "in_production" });
        status1.StatusCode.Should().Be(HttpStatusCode.OK);

        var status2 = await _client.PostAsJsonAsync("/api/status", new { bookingId, status = "gallery_delivered" });
        status2.StatusCode.Should().Be(HttpStatusCode.OK);

        var deliveredState = JsonNode.Parse(await status2.Content.ReadAsStringAsync())!["state"]!;
        var updatedBooking = deliveredState["bookings"]!.AsArray().First(b => b!["id"]!.ToString() == bookingId);
        var photos = updatedBooking!["gallery"]?["photos"]?.AsArray();
        photos.Should().NotBeNull();
        photos!.Count.Should().BeGreaterThan(0);
        var photoId = photos[0]!["id"]!.ToString();

        // 3. Switch back to client view to toggle favorite & submit review
        await _client.PostAsJsonAsync("/api/role", new { role = "client" });

        var favRes = await _client.PostAsJsonAsync("/api/favorite", new { bookingId, photoId });
        favRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var reviewRes = await _client.PostAsJsonAsync("/api/review", new { bookingId, rating = 5, comment = "Exquisite images and swift delivery!" });
        reviewRes.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
