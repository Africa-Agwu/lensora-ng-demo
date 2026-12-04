using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Lensora.Infrastructure.Persistence;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Identity.Features.Seed;
using Lensora.Modules.Messaging.Contracts;
using Lensora.Modules.Messaging.Domain;
using Lensora.Modules.Studios.Features.Seed;
using Microsoft.Extensions.DependencyInjection;

namespace Lensora.IntegrationTests.Endpoints;

public class RealtimeHubTests : IClassFixture<LensoraApiFactory>
{
    private readonly LensoraApiFactory _factory;

    public RealtimeHubTests(LensoraApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task RealtimeHubNegotiate_RequiresAuth_AndIssuesTokenWhenSignedIn()
    {
        // Unauthenticated negotiate must be rejected with 401
        var anonClient = _factory.CreateClient();
        var anonRes = await anonClient.PostAsync("/hubs/realtime/negotiate?negotiateVersion=1", null);
        anonRes.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // Signed-in user negotiates SignalR connection cleanly
        var client = _factory.CreateClient();
        var loginRes = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "client@lensora.com",
            password = "Password123!"
        });
        loginRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var negotiateRes = await client.PostAsync("/hubs/realtime/negotiate?negotiateVersion=1", null);
        negotiateRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await negotiateRes.Content.ReadFromJsonAsync<JsonElement>();
        json.TryGetProperty("connectionId", out var connId).Should().BeTrue();
        connId.GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task SendMessage_WithSignalRDispatcher_PersistsAndBroadcastsWithoutError()
    {
        var client = _factory.CreateClient();
        await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "client@lensora.com",
            password = "Password123!"
        });

        var msgRes = await client.PostAsJsonAsync("/api/messages", new
        {
            studioId = StudioSeedService.DemoStudioId,
            content = "Testing realtime SignalR broadcast!"
        });
        msgRes.StatusCode.Should().Be(HttpStatusCode.Created);

        var dto = await msgRes.Content.ReadFromJsonAsync<MessageDto>();
        dto.Should().NotBeNull();
        dto!.Content.Should().Be("Testing realtime SignalR broadcast!");
    }

    [Fact]
    public async Task EditMessage_AllowsSenderWithinTenMinutes_AndRejectsUnauthorizedOrOtherUser()
    {
        var senderClient = _factory.CreateClient();
        await senderClient.PostAsJsonAsync("/api/auth/login", new
        {
            email = "client@lensora.com",
            password = "Password123!"
        });

        var studioClient = _factory.CreateClient();
        await studioClient.PostAsJsonAsync("/api/auth/login", new
        {
            email = "creative@lensora.com",
            password = "Password123!"
        });

        var anonClient = _factory.CreateClient();

        // 1. Send message
        var sendRes = await senderClient.PostAsJsonAsync("/api/messages", new
        {
            studioId = StudioSeedService.DemoStudioId,
            content = "Original typo mssage"
        });
        sendRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var sent = await sendRes.Content.ReadFromJsonAsync<MessageDto>();
        sent.Should().NotBeNull();
        sent!.EditedAtUtc.Should().BeNull();

        // 2. Unauthenticated user cannot edit
        var unauthEdit = await anonClient.PutAsJsonAsync($"/api/messages/{sent.Id}", new
        {
            content = "Hacked"
        });
        unauthEdit.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // 3. Recipient (studio owner) cannot edit sender's message
        var otherUserEdit = await studioClient.PutAsJsonAsync($"/api/messages/{sent.Id}", new
        {
            content = "Altered by studio"
        });
        otherUserEdit.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        // 4. Original sender edits within 10-minute window
        var validEdit = await senderClient.PutAsJsonAsync($"/api/messages/{sent.Id}", new
        {
            content = "Fixed message text"
        });
        validEdit.StatusCode.Should().Be(HttpStatusCode.OK);
        var edited = await validEdit.Content.ReadFromJsonAsync<MessageDto>();
        edited.Should().NotBeNull();
        edited!.Content.Should().Be("Fixed message text");
        edited.EditedAtUtc.Should().NotBeNull();

        // 5. Message older than 10 minutes must be rejected with 400 BadRequest
        Guid expiredMsgId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LensoraDbContext>();
            var expiredMsg = Message.Create(
                sent.ThreadId,
                IdentitySeedService.DemoClientId,
                "Customer",
                "Too old to edit",
                createdAtUtc: DateTime.UtcNow.AddMinutes(-11)
            );
            db.Set<Message>().Add(expiredMsg);
            await db.SaveChangesAsync();
            expiredMsgId = expiredMsg.Id;
        }

        var expiredEdit = await senderClient.PutAsJsonAsync($"/api/messages/{expiredMsgId}", new
        {
            content = "Attempt after 10 minutes"
        });
        expiredEdit.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
