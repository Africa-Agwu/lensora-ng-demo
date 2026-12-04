using System.Net;
using System.Text.Json;
using FluentAssertions;
using Lensora.Api.Features.System;
using Lensora.IntegrationTests.Infrastructure;
using Xunit;

namespace Lensora.IntegrationTests.Endpoints;

public class HealthEndpointsTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public HealthEndpointsTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetHealthLive_ShouldReturnHealthy()
    {
        var response = await _client.GetAsync("/health/live");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Be("Healthy");
    }

    [Fact]
    public async Task GetApiHealth_ThroughWolverine_ShouldReturnSystemStatus()
    {
        var response = await _client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        var status = JsonSerializer.Deserialize<SystemStatusResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        status.Should().NotBeNull();
        status!.Ok.Should().BeTrue();
        status.Service.Should().Be("Lensora API");
        status.Version.Should().Be("1.0.0");
        status.Storage.Should().Contain("PostgreSQL");
    }
}
