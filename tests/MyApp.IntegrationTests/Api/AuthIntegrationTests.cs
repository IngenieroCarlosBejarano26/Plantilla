using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MyApp.Application.Identity.Commands.Login;

namespace MyApp.IntegrationTests.Api;

public sealed class AuthIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(_ => { }).CreateClient();
    }

    [Fact]
    public async Task Login_WithAdminCredentials_ReturnsToken()
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/v1/Auth/login", new LoginCommand("admin@myapp.local", "Admin123!"));

        response.IsSuccessStatusCode.Should().BeTrue();
        string content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("token");
    }
}
