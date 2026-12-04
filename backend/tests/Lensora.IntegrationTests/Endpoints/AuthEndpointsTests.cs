using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Lensora.IntegrationTests.Infrastructure;
using Lensora.Modules.Identity.Contracts;
using Lensora.Modules.Identity.Features.Login;
using Lensora.Modules.Identity.Features.Register;
using Microsoft.AspNetCore.Mvc;

namespace Lensora.IntegrationTests.Endpoints;

public class AuthEndpointsTests : IClassFixture<LensoraApiFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(LensoraApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsSuccessAndAuthCookie()
    {
        // Arrange
        var uniqueEmail = $"photographer_{Guid.NewGuid():N}@lensora.test";
        var request = new RegisterRequest(
            Email: uniqueEmail,
            Password: "SecurePassword123!",
            FirstName: "Chidi",
            LastName: "Anike",
            Role: "StudioOwner",
            PhoneNumber: "+234 801 111 2222",
            StudioName: "Anike Imagery"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        authResponse.Should().NotBeNull();
        authResponse!.Success.Should().BeTrue();
        authResponse.User.Should().NotBeNull();
        authResponse.User!.Email.Should().Be(uniqueEmail.ToLowerInvariant());
        authResponse.User.FullName.Should().Be("Chidi Anike");
        authResponse.User.Role.Should().Be("StudioOwner");

        // Verify Set-Cookie header is issued
        response.Headers.Should().ContainKey("Set-Cookie");
        var setCookie = string.Join(";", response.Headers.GetValues("Set-Cookie"));
        setCookie.Should().Contain("Lensora.Auth");
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Returns409Conflict()
    {
        // Arrange
        var request = new RegisterRequest(
            Email: "client@lensora.com", // Seeded user
            Password: "AnotherPassword123!",
            FirstName: "Duplicate",
            LastName: "User"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Title.Should().Be("User Already Exists");
    }

    [Fact]
    public async Task Register_WithInvalidPassword_Returns400BadRequest()
    {
        // Arrange
        var request = new RegisterRequest(
            Email: "shortpass@lensora.test",
            Password: "short",
            FirstName: "Short",
            LastName: "Pass"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_WithSeededCredentials_ReturnsSuccessAndAuthCookie()
    {
        // Arrange - seeded persona client@lensora.com / Password123!
        var request = new LoginRequest("client@lensora.com", "Password123!");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        authResponse.Should().NotBeNull();
        authResponse!.Success.Should().BeTrue();
        authResponse.User.Should().NotBeNull();
        authResponse.User!.Email.Should().Be("client@lensora.com");
        authResponse.User.FullName.Should().Be("Amara Okonkwo");

        response.Headers.Should().ContainKey("Set-Cookie");
    }

    [Fact]
    public async Task Login_WithInvalidPassword_Returns401Unauthorized()
    {
        // Arrange
        var request = new LoginRequest("client@lensora.com", "WrongPassword123!");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCurrentUser_WhenUnauthenticated_ReturnsNotAuthenticated()
    {
        // Act
        var response = await _client.GetAsync("/api/auth/me");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK, because: $"Response content was: {content}");
        content.Should().Contain("\"isAuthenticated\":false");
    }
}
