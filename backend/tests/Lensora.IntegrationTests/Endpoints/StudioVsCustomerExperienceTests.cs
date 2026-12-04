using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Bookings.Contracts;
using Lensora.Modules.Galleries.Contracts;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Payments.Contracts;
using Lensora.Modules.Services.Features.Seed;
using Lensora.Modules.Studios.Features.Seed;

namespace Lensora.IntegrationTests.Endpoints;

public class StudioVsCustomerExperienceTests : IClassFixture<LensoraApiFactory>
{
    private readonly LensoraApiFactory _factory;

    public StudioVsCustomerExperienceTests(LensoraApiFactory factory)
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
    public async Task StudioEarnings_EnforcesAuthAndReturnsLedgerMetrics()
    {
        var anonClient = _factory.CreateClient();
        (await anonClient.GetAsync("/api/payments/studio-earnings")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var customerClient = await LoginAsync("client@lensora.com", "Password123!");
        (await customerClient.GetAsync("/api/payments/studio-earnings")).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var studioClient = await LoginAsync("creative@lensora.com", "Password123!");
        var res = await studioClient.GetAsync("/api/payments/studio-earnings");
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var summary = await res.Content.ReadFromJsonAsync<StudioEarningsSummaryDto>();
        summary.Should().NotBeNull();
        summary!.StudioId.Should().Be(StudioSeedService.DemoStudioId);
        summary.TotalGrossMinorUnits.Should().BeGreaterThan(0);
        summary.NetStudioEarningsMinorUnits.Should().BeGreaterThan(0);
        summary.Attribution.Should().Contain(a => a.Source == "Marketplace");
        summary.Attribution.Should().Contain(a => a.Source == "StudioLink");
        summary.Attribution.Should().Contain(a => a.Source == "External");
    }

    [Fact]
    public async Task BookingContactReveal_And_BalanceSettlement_WorkEndToEnd()
    {
        var customerClient = await LoginAsync("client@lensora.com", "Password123!");
        var studioClient = await LoginAsync("creative@lensora.com", "Password123!");

        // 1. Customer creates booking via StudioLink attribution
        var createRes = await customerClient.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(
            StudioId: StudioSeedService.DemoStudioId,
            PackageId: ServicesSeedService.DemoPackageEditorialId,
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)),
            ShootTime: "15:00",
            LocationAddress: "Lekki Phase 1, Lagos",
            SelectedAddOnIds: null,
            Notes: "Lookbook campaign",
            Source: "StudioLink"
        ));
        createRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var pendingBooking = await createRes.Content.ReadFromJsonAsync<BookingDto>();
        pendingBooking.Should().NotBeNull();
        pendingBooking!.Source.Should().Be("StudioLink");
        pendingBooking.Status.Should().Be("PendingPayment");
        // Phone must stay redacted before deposit confirmation
        pendingBooking.StudioPhone.Should().BeNull();

        // 2. Balance initialization must fail before deposit is confirmed
        var premBalanceRes = await customerClient.PostAsJsonAsync("/api/payments/initialize-balance",
            new InitializePaymentRequest(pendingBooking.Id, "http://localhost:5173/callback"));
        premBalanceRes.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // 3. Pay & verify 35% deposit
        var depInitRes = await customerClient.PostAsJsonAsync("/api/payments/initialize",
            new InitializePaymentRequest(pendingBooking.Id, "http://localhost:5173/callback"));
        depInitRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var depInit = await depInitRes.Content.ReadFromJsonAsync<InitializePaymentResponse>();

        var depVerifyRes = await customerClient.PostAsJsonAsync("/api/payments/verify",
            new VerifyPaymentRequest(depInit!.Reference));
        depVerifyRes.StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. Confirmed booking reveals studio direct contact phone & retains 65% balance remaining
        var confirmedRes = await customerClient.GetAsync($"/api/bookings/{pendingBooking.Id}");
        confirmedRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var confirmedBooking = await confirmedRes.Content.ReadFromJsonAsync<BookingDto>();
        confirmedBooking!.Status.Should().Be("Confirmed");
        confirmedBooking.StudioPhone.Should().NotBeNullOrWhiteSpace();
        confirmedBooking.Financials.BalanceRemainingMinorUnits.Should().BeGreaterThan(0);

        // 5. Studio owner cannot call initialize-balance on customer's behalf (403), customer can
        var studioBalanceAttempt = await studioClient.PostAsJsonAsync("/api/payments/initialize-balance",
            new InitializePaymentRequest(pendingBooking.Id, "http://localhost:5173/callback"));
        studioBalanceAttempt.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var balInitRes = await customerClient.PostAsJsonAsync("/api/payments/initialize-balance",
            new InitializePaymentRequest(pendingBooking.Id, "http://localhost:5173/callback"));
        balInitRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var balInit = await balInitRes.Content.ReadFromJsonAsync<InitializePaymentResponse>();
        balInit!.AmountMinorUnits.Should().Be(confirmedBooking.Financials.BalanceRemainingMinorUnits);

        var balVerifyRes = await customerClient.PostAsJsonAsync("/api/payments/verify",
            new VerifyPaymentRequest(balInit.Reference));
        balVerifyRes.StatusCode.Should().Be(HttpStatusCode.OK);

        // 6. Verify remaining balance is now zero
        var settledRes = await customerClient.GetAsync($"/api/bookings/{pendingBooking.Id}");
        var settledBooking = await settledRes.Content.ReadFromJsonAsync<BookingDto>();
        settledBooking!.Financials.BalanceRemainingMinorUnits.Should().Be(0);
        settledBooking.Financials.DepositPaidMinorUnits.Should().Be(settledBooking.Financials.SubtotalMinorUnits);
    }

    [Fact]
    public async Task ExternalBooking_And_GalleryDelivery_WorkForStudioCockpit()
    {
        var customerClient = await LoginAsync("client@lensora.com", "Password123!");
        var studioClient = await LoginAsync("creative@lensora.com", "Password123!");

        // 1. Customer cannot log an external booking
        var forbiddenExt = await customerClient.PostAsJsonAsync("/api/bookings/external", new CreateExternalBookingRequest(
            PackageId: null,
            CustomPackageName: "Private Gala Shoot",
            CustomPriceMinorUnits: 30_000_000,
            Currency: "NGN",
            ClientName: "Tunde Bakare",
            ClientEmail: "tunde@example.com",
            ClientPhone: "+234 809 111 2222",
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
            ShootTime: "18:00",
            LocationAddress: "Ikoyi Club, Lagos",
            DepositPaidMinorUnits: 15_000_000,
            Notes: "Logged via studio cockpit"
        ));
        forbiddenExt.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // 2. Studio owner creates an external booking (0% platform commission)
        var extRes = await studioClient.PostAsJsonAsync("/api/bookings/external", new CreateExternalBookingRequest(
            PackageId: ServicesSeedService.DemoPackageEditorialId,
            CustomPackageName: null,
            CustomPriceMinorUnits: null,
            Currency: "NGN",
            ClientName: "Ngozi Okafor",
            ClientEmail: "ngozi@example.com",
            ClientPhone: "+234 802 555 0199",
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(12)),
            ShootTime: "09:30",
            LocationAddress: "Banana Island, Ikoyi",
            DepositPaidMinorUnits: 20_000_000,
            Notes: "Instagram referral"
        ));
        extRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var externalBooking = await extRes.Content.ReadFromJsonAsync<BookingDto>();
        externalBooking.Should().NotBeNull();
        externalBooking!.Source.Should().Be("External");
        externalBooking.Status.Should().Be("Confirmed");
        externalBooking.CustomerName.Should().Be("Ngozi Okafor");
        externalBooking.Financials.CommissionAmountMinorUnits.Should().Be(0);

        // 3. Create a customer booking and confirm deposit, then deliver proofing gallery
        var custBookRes = await customerClient.PostAsJsonAsync("/api/bookings", new CreateBookingRequest(
            StudioId: StudioSeedService.DemoStudioId,
            PackageId: ServicesSeedService.DemoPackageEditorialId,
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            ShootTime: "11:00",
            LocationAddress: "Victoria Island, Lagos"
        ));
        var custBooking = await custBookRes.Content.ReadFromJsonAsync<BookingDto>();

        var depInit = await (await customerClient.PostAsJsonAsync("/api/payments/initialize",
            new InitializePaymentRequest(custBooking!.Id, "http://localhost:5173/cb"))).Content.ReadFromJsonAsync<InitializePaymentResponse>();
        await customerClient.PostAsJsonAsync("/api/payments/verify", new VerifyPaymentRequest(depInit!.Reference));

        var deliverRequest = new DeliverBookingGalleryRequest(
            BookingId: custBooking.Id,
            Title: "Victoria Island Editorial Proofs",
            CoverImageUrl: "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80",
            Items:
            [
                new DeliverMediaItemInput(
                    "Golden Hour Frame 01",
                    "https://images.unsplash.com/photo-1519741497674-611481863552?auto=format&fit=crop&w=1200&q=80",
                    null,
                    "portrait",
                    "Portraits"
                ),
                new DeliverMediaItemInput(
                    "Reception Detail 02",
                    "https://images.unsplash.com/photo-1511285560929-80b456fea0bc?auto=format&fit=crop&w=1200&q=80",
                    null,
                    "landscape",
                    "Details"
                )
            ],
            MarkBookingCompleted: true
        );

        // Customer cannot deliver gallery for their own booking
        (await customerClient.PostAsJsonAsync("/api/galleries/deliver", deliverRequest)).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // Studio delivers gallery
        var deliverRes = await studioClient.PostAsJsonAsync("/api/galleries/deliver", deliverRequest);
        deliverRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var deliveredGallery = await deliverRes.Content.ReadFromJsonAsync<GalleryDto>();
        deliveredGallery.Should().NotBeNull();
        deliveredGallery!.BookingId.Should().Be(custBooking.Id);
        deliveredGallery.MediaCount.Should().Be(2);

        // Booking transitioned to Completed & Customer sees gallery in /api/galleries/my + receives Notification
        var updatedBooking = await (await customerClient.GetAsync($"/api/bookings/{custBooking.Id}")).Content.ReadFromJsonAsync<BookingDto>();
        updatedBooking!.Status.Should().Be("Completed");

        var myGalleries = await (await customerClient.GetAsync("/api/galleries/my")).Content.ReadFromJsonAsync<List<GalleryDto>>();
        myGalleries.Should().Contain(g => g.Id == deliveredGallery.Id && g.BookingId == custBooking.Id);

        var myNotifications = await (await customerClient.GetAsync("/api/notifications")).Content.ReadFromJsonAsync<NotificationsListResponse>();
        myNotifications.Should().NotBeNull();
        myNotifications!.Items.Should().Contain(n => n.ReferenceId == deliveredGallery.Id && n.Category == "Gallery");
    }
}
