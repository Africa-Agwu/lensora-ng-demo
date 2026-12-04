using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Administration.Contracts;
using Lensora.Modules.Notifications.Contracts;
using Lensora.Modules.Studios.Features.Seed;
using Lensora.Modules.Subscriptions.Contracts;

namespace Lensora.IntegrationTests.Endpoints;

public class SubscriptionsNotificationsAdminTests : IClassFixture<LensoraApiFactory>
{
    private readonly LensoraApiFactory _factory;

    public SubscriptionsNotificationsAdminTests(LensoraApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync(string email, string password)
    {
        var client = _factory.CreateClient();
        var loginRes = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        loginRes.StatusCode.Should().Be(HttpStatusCode.OK);
        return client;
    }

    [Fact]
    public async Task SwaggerAndOpenApi_AreServedAndContainModuleEndpoints()
    {
        var client = _factory.CreateClient();

        var swaggerUi = await client.GetAsync("/swagger/index.html");
        swaggerUi.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await swaggerUi.Content.ReadAsStringAsync();
        html.Should().Contain("Lensora API");

        var openApiRes = await client.GetAsync("/openapi/v1.json");
        openApiRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var doc = JsonNode.Parse(await openApiRes.Content.ReadAsStringAsync())!;
        var paths = doc["paths"]!.AsObject();
        paths.ContainsKey("/api/subscriptions/plans").Should().BeTrue();
        paths.ContainsKey("/api/notifications").Should().BeTrue();
        paths.ContainsKey("/api/admin/overview").Should().BeTrue();
    }

    [Fact]
    public async Task Subscriptions_Lifecycle_EnforcesOwnershipAndCreatesInvoices()
    {
        var anonClient = _factory.CreateClient();

        // 1. Plans endpoint is public
        var plansRes = await anonClient.GetAsync("/api/subscriptions/plans");
        plansRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var plans = await plansRes.Content.ReadFromJsonAsync<List<SubscriptionPlanDto>>();
        plans.Should().NotBeNull();
        plans!.Select(p => p.Code).Should().Contain(new[] { "starter", "pro", "enterprise" });

        // 2. /api/subscriptions/my requires authentication
        var unauthMy = await anonClient.GetAsync("/api/subscriptions/my");
        unauthMy.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 3. Regular client gets 403 on subscribe
        var customerClient = await CreateAuthenticatedClientAsync("client@lensora.com", "Password123!");
        var forbiddenSub = await customerClient.PostAsJsonAsync("/api/subscriptions/subscribe",
            new SubscribeStudioRequest("enterprise", "Annual"));
        forbiddenSub.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // 4. Studio owner upgrades to Enterprise Annual & cancels at period end
        var studioClient = await CreateAuthenticatedClientAsync("creative@lensora.com", "Password123!");
        var mySubRes = await studioClient.GetAsync("/api/subscriptions/my");
        mySubRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var upgradeRes = await studioClient.PostAsJsonAsync("/api/subscriptions/subscribe",
            new SubscribeStudioRequest("enterprise", "Annual"));
        upgradeRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var upgraded = await upgradeRes.Content.ReadFromJsonAsync<StudioSubscriptionDto>();
        upgraded!.PlanCode.Should().Be("enterprise");
        upgraded.CommissionRatePercent.Should().Be(5.0m);
        upgraded.RecentInvoices.Should().NotBeEmpty();

        var cancelRes = await studioClient.PostAsJsonAsync("/api/subscriptions/cancel",
            new CancelSubscriptionRequest(Immediate: false));
        cancelRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var cancelled = await cancelRes.Content.ReadFromJsonAsync<StudioSubscriptionDto>();
        cancelled!.CancelAtPeriodEnd.Should().BeTrue();

        // Restore Pro Monthly so seeded state stays predictable for other assertions
        await studioClient.PostAsJsonAsync("/api/subscriptions/subscribe",
            new SubscribeStudioRequest("pro", "Monthly"));
    }

    [Fact]
    public async Task Notifications_NewRegistrationDispatchesWelcomeAndSupportsPreferences()
    {
        var client = _factory.CreateClient();
        var uniqueEmail = $"notif-{Guid.NewGuid():N}@example.test";

        // Register a new user -> triggers Wolverine UserRegisteredEvent -> OnUserRegisteredNotificationHandler
        var regRes = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email = uniqueEmail,
            password = "Password123!",
            firstName = "Zainab",
            lastName = "Bello",
            role = "Customer"
        });
        regRes.StatusCode.Should().Be(HttpStatusCode.OK);

        // Fetch notifications (cookie set by /register)
        var listRes = await client.GetAsync("/api/notifications");
        listRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var list = await listRes.Content.ReadFromJsonAsync<NotificationsListResponse>();
        list.Should().NotBeNull();
        list!.UnreadCount.Should().BeGreaterThanOrEqualTo(1);
        list.Items.Should().Contain(n => n.Title.Contains("Welcome to Lensora"));

        // Mark all as read
        var readAllRes = await client.PostAsync("/api/notifications/read-all", null);
        readAllRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var afterRead = await (await client.GetAsync("/api/notifications")).Content.ReadFromJsonAsync<NotificationsListResponse>();
        afterRead!.UnreadCount.Should().Be(0);

        // Update notification preferences
        var prefPut = await client.PutAsJsonAsync("/api/notifications/preferences",
            new UpdateNotificationPreferencesRequest(true, false, true, true));
        prefPut.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedPref = await prefPut.Content.ReadFromJsonAsync<NotificationPreferenceDto>();
        updatedPref!.EmailMessages.Should().BeFalse();
        updatedPref.EmailMarketing.Should().BeTrue();
    }

    [Fact]
    public async Task Administration_EnforcesPlatformAdminRoleAndRecordsAuditLogs()
    {
        var anonClient = _factory.CreateClient();
        (await anonClient.GetAsync("/api/admin/overview")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // Non-admin user receives 403 Forbidden
        var customerClient = await CreateAuthenticatedClientAsync("client@lensora.com", "Password123!");
        (await customerClient.GetAsync("/api/admin/overview")).StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // PlatformAdmin succeeds and records audit trail
        var adminClient = await CreateAuthenticatedClientAsync("admin@lensora.com", "Password123!");
        var overviewRes = await adminClient.GetAsync("/api/admin/overview");
        overviewRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var overview = await overviewRes.Content.ReadFromJsonAsync<PlatformOverviewDto>();
        overview!.TotalUsers.Should().BeGreaterThanOrEqualTo(3);
        overview.TotalStudios.Should().BeGreaterThanOrEqualTo(1);

        var verifyRes = await adminClient.PatchAsJsonAsync(
            $"/api/admin/studios/{StudioSeedService.DemoStudioId}/verification",
            new UpdateStudioVerificationRequest(true, "KYC docs verified"));
        verifyRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var settingRes = await adminClient.PutAsJsonAsync(
            "/api/admin/settings/DefaultCommissionPercentage",
            new UpdatePlatformSettingRequest("12.0"));
        settingRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var auditRes = await adminClient.GetAsync("/api/admin/audit-logs");
        auditRes.StatusCode.Should().Be(HttpStatusCode.OK);
        var logs = await auditRes.Content.ReadFromJsonAsync<List<AuditLogDto>>();
        logs.Should().Contain(l => l.Action == "StudioVerified");
        logs.Should().Contain(l => l.Action == "PlatformSettingUpdated");
    }
}
