using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Bookings.Contracts;
using Lensora.Modules.Bookings.Features.Seed;
using Lensora.Modules.Identity.Features.Login;
using Lensora.Modules.Payments.Contracts;
using Lensora.Modules.Services.Contracts;
using Lensora.Modules.Services.Features.Seed;
using Lensora.Modules.Studios.Features.Seed;

namespace Lensora.IntegrationTests.Endpoints;

public class BookingsPaymentsTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public BookingsPaymentsTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetMyBookings_ReturnsSeededConfirmedBooking()
    {
        // Act
        var response = await _client.GetAsync("/api/bookings/my");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var bookings = await response.Content.ReadFromJsonAsync<List<BookingDto>>();
        bookings.Should().NotBeNull();
        bookings.Should().NotBeEmpty();

        var demoBooking = bookings!.FirstOrDefault(b => b.Id == BookingSeedService.DemoBookingId);
        demoBooking.Should().NotBeNull();
        demoBooking!.Status.Should().Be("Confirmed");
        demoBooking.Financials.DepositPercentage.Should().Be(35.0m);
        demoBooking.Financials.CommissionRatePercentage.Should().Be(12.0m);
        demoBooking.Financials.DepositPaidMinorUnits.Should().Be(demoBooking.Financials.DepositRequiredMinorUnits);
    }

    [Fact]
    public async Task CreateBooking_WithPackage_CalculatesFinancialsCorrectly()
    {
        // Arrange
        var request = new CreateBookingRequest(
            StudioId: StudioSeedService.DemoStudioId,
            PackageId: ServicesSeedService.DemoPackageHeritageWeddingId,
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(14)),
            ShootTime: "10:00",
            LocationAddress: "Eko Hotel & Suites, Victoria Island, Lagos",
            SelectedAddOnIds: null,
            Notes: "Capture drone overheads during arrival."
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/bookings", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var booking = await response.Content.ReadFromJsonAsync<BookingDto>();
        booking.Should().NotBeNull();
        booking!.Status.Should().Be("PendingPayment");
        booking.Financials.PackagePriceMinorUnits.Should().Be(75_000_000); // ₦750,000
        booking.Financials.SubtotalMinorUnits.Should().Be(75_000_000);
        booking.Financials.DepositRequiredMinorUnits.Should().Be(26_250_000); // 35% of ₦750k = ₦262.5k
        booking.Financials.CommissionAmountMinorUnits.Should().Be(9_000_000); // 12% of ₦750k = ₦90k
        booking.Financials.StudioEarningsMinorUnits.Should().Be(66_000_000); // ₦660k
        booking.Financials.DepositPaidMinorUnits.Should().Be(0);
    }

    [Fact]
    public async Task PaymentWorkflow_InitializeAndVerify_ConfirmsBooking()
    {
        // 1. Create a booking in PendingPayment
        var createRequest = new CreateBookingRequest(
            StudioId: StudioSeedService.DemoStudioId,
            PackageId: ServicesSeedService.DemoPackageHeritageWeddingId,
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(20)),
            ShootTime: "14:00",
            LocationAddress: "The Five Palm, Oniru, Lagos",
            Notes: "Sunset photoshoot"
        );

        var createResponse = await _client.PostAsJsonAsync("/api/bookings", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdBooking = await createResponse.Content.ReadFromJsonAsync<BookingDto>();
        createdBooking.Should().NotBeNull();

        // 2. Initialize Payment
        var initRequest = new InitializePaymentRequest(
            BookingId: createdBooking!.Id,
            CallbackUrl: "http://localhost:5173/payment/callback"
        );

        var initResponse = await _client.PostAsJsonAsync("/api/payments/initialize", initRequest);
        initResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var initResult = await initResponse.Content.ReadFromJsonAsync<InitializePaymentResponse>();
        initResult.Should().NotBeNull();
        initResult!.Success.Should().BeTrue();
        initResult.Reference.Should().StartWith("PAY-");
        initResult.CheckoutUrl.Should().NotBeEmpty();

        // 3. Verify Payment
        var verifyRequest = new VerifyPaymentRequest(initResult.Reference);
        var verifyResponse = await _client.PostAsJsonAsync("/api/payments/verify", verifyRequest);
        verifyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var verifyResult = await verifyResponse.Content.ReadFromJsonAsync<VerifyPaymentResponse>();
        verifyResult.Should().NotBeNull();
        verifyResult!.Success.Should().BeTrue();
        verifyResult.Status.Should().Be("Successful");

        // 4. Check Booking is now Confirmed
        var bookingResponse = await _client.GetAsync($"/api/bookings/{createdBooking.Id}");
        bookingResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedBooking = await bookingResponse.Content.ReadFromJsonAsync<BookingDto>();
        updatedBooking.Should().NotBeNull();
        updatedBooking!.Status.Should().Be("Confirmed");
        updatedBooking.Financials.DepositPaidMinorUnits.Should().Be(updatedBooking.Financials.DepositRequiredMinorUnits);
    }

    [Fact]
    public async Task UpdateBookingStatus_TransitionsThroughLifecycle()
    {
        // Arrange - create a dedicated booking for lifecycle transition
        var createRequest = new CreateBookingRequest(
            StudioId: StudioSeedService.DemoStudioId,
            PackageId: ServicesSeedService.DemoPackageEditorialId,
            ShootDate: DateOnly.FromDateTime(DateTime.UtcNow.AddDays(25)),
            ShootTime: "12:00",
            LocationAddress: "Ikeja GRA, Lagos",
            Notes: "Editorial session"
        );
        var createResponse = await _client.PostAsJsonAsync("/api/bookings", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<BookingDto>();
        var bookingId = created!.Id;

        // Act 1: Transition to InProgress
        var patchResponse1 = await _client.PatchAsJsonAsync($"/api/bookings/{bookingId}/status", new UpdateBookingStatusRequest("InProgress"));
        patchResponse1.StatusCode.Should().Be(HttpStatusCode.OK);
        var booking1 = await patchResponse1.Content.ReadFromJsonAsync<BookingDto>();
        booking1!.Status.Should().Be("InProgress");

        // Act 2: Transition to Completed
        var patchResponse2 = await _client.PatchAsJsonAsync($"/api/bookings/{bookingId}/status", new UpdateBookingStatusRequest("Completed"));
        patchResponse2.StatusCode.Should().Be(HttpStatusCode.OK);
        var booking2 = await patchResponse2.Content.ReadFromJsonAsync<BookingDto>();
        booking2!.Status.Should().Be("Completed");
        booking2.CompletedAtUtc.Should().NotBeNull();
    }
}
