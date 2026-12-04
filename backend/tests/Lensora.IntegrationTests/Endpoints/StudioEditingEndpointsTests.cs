using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Availability.Features.ManageAvailability;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Services.Contracts;
using Lensora.Modules.Studios.Contracts;
using Lensora.Modules.Studios.Features.Portfolio;
using Lensora.Modules.Studios.Features.Seed;

namespace Lensora.IntegrationTests.Endpoints;

public class StudioEditingEndpointsTests : IClassFixture<LensoraApiFactory>
{
    private readonly LensoraApiFactory _factory;

    public StudioEditingEndpointsTests(LensoraApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> LoginAsync(string email, string password)
    {
        var client = _factory.CreateClient();
        var res = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        return client;
    }

    [Fact]
    public async Task UserProfile_CanBeUpdatedWhenAuthenticated()
    {
        var client = await LoginAsync("client@lensora.com", "Password123!");

        var updateRes = await client.PutAsJsonAsync("/api/auth/profile", new
        {
            firstName = "Amara",
            lastName = "Okonkwo-Updated",
            phoneNumber = "+234 803 999 8888"
        });
        updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateRes.Content.ReadFromJsonAsync<AuthUserDto>();
        updated!.LastName.Should().Be("Okonkwo-Updated");
        updated.PhoneNumber.Should().Be("+234 803 999 8888");
    }

    [Fact]
    public async Task StudioPackagesAndAddOns_SupportFullCreateUpdateDeleteLifecycle()
    {
        var ownerClient = await LoginAsync("creative@lensora.com", "Password123!");
        var customerClient = await LoginAsync("client@lensora.com", "Password123!");

        // 1. Create package
        var createRes = await ownerClient.PostAsJsonAsync("/api/packages", new CreatePackageRequest(
            StudioSeedService.DemoStudioId,
            "Custom Brand Campaign",
            "Commercial shoot for founders",
            25_000_000,
            "NGN",
            4,
            5,
            ["20 edited shots", "Commercial license"],
            true));
        createRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var pkg = await createRes.Content.ReadFromJsonAsync<ServicePackageDto>();
        pkg.Should().NotBeNull();

        // 2. Customer cannot edit another studio's package
        var forbiddenRes = await customerClient.PutAsJsonAsync($"/api/packages/{pkg!.Id}", new UpdatePackageRequest(
            "Hacked", "Hacked", 1000, "NGN", 1, 1, ["x"], false, true));
        forbiddenRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // 3. Owner updates package rate & details
        var updateRes = await ownerClient.PutAsJsonAsync($"/api/packages/{pkg.Id}", new UpdatePackageRequest(
            "Custom Brand Campaign Pro",
            "Expanded studio + on-location shoot",
            32_000_000,
            "NGN",
            6,
            4,
            ["35 edited shots", "Full commercial license"],
            true,
            true));
        updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateRes.Content.ReadFromJsonAsync<ServicePackageDto>();
        updated!.Name.Should().Be("Custom Brand Campaign Pro");
        updated.PriceMinorUnits.Should().Be(32_000_000);

        // 4. Owner adds and deletes an add-on
        var addOnRes = await ownerClient.PostAsJsonAsync($"/api/packages/{pkg.Id}/addons", new
        {
            name = "Express 24h Delivery",
            description = "Next-day gallery delivery",
            priceMinorUnits = 5_000_000L,
            currency = "NGN"
        });
        addOnRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var addOn = await addOnRes.Content.ReadFromJsonAsync<ServiceAddOnDto>();
        addOn!.PriceMajor.Should().Be(50_000m);

        var delAddOnRes = await ownerClient.DeleteAsync($"/api/packages/{pkg.Id}/addons/{addOn.Id}");
        delAddOnRes.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 5. Owner deletes package
        var delPkgRes = await ownerClient.DeleteAsync($"/api/packages/{pkg.Id}");
        delPkgRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task StudioSchedule_CanBeUpdatedByOwner()
    {
        var ownerClient = await LoginAsync("creative@lensora.com", "Password123!");

        var updateRes = await ownerClient.PutAsJsonAsync(
            $"/api/studios/{StudioSeedService.DemoStudioId}/availability/schedule",
            new UpdateStudioScheduleRequest([1, 2, 3, 4, 5], ["2099-12-25", "2099-12-26"]));

        updateRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var schedule = await updateRes.Content.ReadFromJsonAsync<StudioScheduleDto>();
        schedule!.WorkingDays.Should().BeEquivalentTo([1, 2, 3, 4, 5]);
        schedule.BlackoutDates.Should().BeEquivalentTo(["2099-12-25", "2099-12-26"]);

        var getRes = await ownerClient.GetAsync($"/api/studios/{StudioSeedService.DemoStudioId}/availability/schedule");
        getRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = await getRes.Content.ReadFromJsonAsync<StudioScheduleDto>();
        fetched!.BlackoutDates.Should().Contain("2099-12-25");
    }

    [Fact]
    public async Task StudioPortfolio_SupportsPhotosVideosAndMediaUploads()
    {
        var anonClient = _factory.CreateClient();
        var ownerClient = await LoginAsync("creative@lensora.com", "Password123!");
        var customerClient = await LoginAsync("client@lensora.com", "Password123!");

        // 1. Seeded portfolio includes both image and video items
        var listRes = await anonClient.GetAsync($"/api/studios/{StudioSeedService.DemoStudioId}/portfolio");
        listRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await listRes.Content.ReadFromJsonAsync<List<StudioPortfolioItemDto>>();
        items.Should().NotBeNull();
        items!.Should().Contain(i => i.MediaType == "image");
        items.Should().Contain(i => i.MediaType == "video");

        // 2. Upload media file as studio owner
        using var form = new MultipartFormDataContent();
        var fakeJpg = new ByteArrayContent([0xFF, 0xD8, 0xFF, 0xE0]);
        fakeJpg.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");
        form.Add(fakeJpg, "file", "editorial.jpg");

        var uploadRes = await ownerClient.PostAsync(
            $"/api/studios/{StudioSeedService.DemoStudioId}/media/upload", form);
        uploadRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var uploaded = await uploadRes.Content.ReadFromJsonAsync<MediaUploadResponse>();
        uploaded!.MediaType.Should().Be("image");
        uploaded.Url.Should().StartWith("/api/media/files/");

        var serveRes = await anonClient.GetAsync(uploaded.Url);
        serveRes.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Non-owner cannot add portfolio items
        var forbiddenRes = await customerClient.PostAsJsonAsync(
            $"/api/studios/{StudioSeedService.DemoStudioId}/portfolio",
            new CreatePortfolioItemRequest("Blocked", "Editorial", "image", uploaded.Url));
        forbiddenRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // 4. Owner adds a video reel showcase item and deletes it cleanly
        var addVideoRes = await ownerClient.PostAsJsonAsync(
            $"/api/studios/{StudioSeedService.DemoStudioId}/portfolio",
            new CreatePortfolioItemRequest(
                "Abuja Luxury Highlight Film",
                "Cinematography",
                "video",
                "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4",
                ThumbnailUrl: uploaded.Url,
                VideoUrl: "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4"));
        addVideoRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdVideo = await addVideoRes.Content.ReadFromJsonAsync<StudioPortfolioItemDto>();
        createdVideo!.MediaType.Should().Be("video");

        var delRes = await ownerClient.DeleteAsync(
            $"/api/studios/{StudioSeedService.DemoStudioId}/portfolio/{createdVideo.Id}");
        delRes.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task PublicStudioSlug_RedactsContactPhoneFromCustomers_WhileExposingToOwner()
    {
        var anonClient = _factory.CreateClient();
        var customerClient = await LoginAsync("client@lensora.com", "Password123!");
        var ownerClient = await LoginAsync("creative@lensora.com", "Password123!");

        var anonStudio = await (await anonClient.GetAsync("/api/studios/adevisuals"))
            .Content.ReadFromJsonAsync<StudioDto>();
        anonStudio!.ContactPhone.Should().BeNull();
        anonStudio.ContactEmail.Should().BeNull();

        var customerStudio = await (await customerClient.GetAsync("/api/studios/adevisuals"))
            .Content.ReadFromJsonAsync<StudioDto>();
        customerStudio!.ContactPhone.Should().BeNull();

        var ownerStudio = await (await ownerClient.GetAsync("/api/studios/adevisuals"))
            .Content.ReadFromJsonAsync<StudioDto>();
        ownerStudio!.ContactPhone.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task StudioOwner_ReplyingToCustomer_CreatesMessageAndNotification()
    {
        var ownerClient = await LoginAsync("creative@lensora.com", "Password123!");
        var customerClient = await LoginAsync("client@lensora.com", "Password123!");

        var sendRes = await ownerClient.PostAsJsonAsync("/api/messages", new SendMessageRequest(
            StudioId: StudioSeedService.DemoStudioId,
            ThreadId: null,
            BookingId: null,
            Content: "We can meet at 8:30 AM for golden-hour prep!",
            RecipientUserId: IdentitySeedService.DemoClientId));
        sendRes.StatusCode.Should().Be(HttpStatusCode.Created);

        var notifsRes = await customerClient.GetAsync("/api/notifications");
        notifsRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var notifs = await notifsRes.Content.ReadFromJsonAsync<NotificationsListResponse>();
        notifs!.Items.Should().Contain(n =>
            n.Category == "Message" &&
            n.Body.Contains("8:30 AM"));
    }
}
