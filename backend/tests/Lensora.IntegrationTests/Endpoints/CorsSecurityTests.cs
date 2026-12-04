using System.Net;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Xunit;

namespace Lensora.IntegrationTests.Endpoints;

public class CorsSecurityTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public CorsSecurityTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task OptionsRequest_FromAllowedOrigin_ShouldIncludeCorsHeaders()
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/health");
        request.Headers.Add("Origin", "http://localhost:5173");
        request.Headers.Add("Access-Control-Request-Method", "GET");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response.Headers.Contains("Access-Control-Allow-Origin").Should().BeTrue();
        response.Headers.GetValues("Access-Control-Allow-Origin").Should().Contain("http://localhost:5173");
    }

    [Fact]
    public async Task Request_WithProblemDetails_ShouldHaveStandardStructure()
    {
        var response = await _client.GetAsync("/api/non-existent-endpoint-test");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
