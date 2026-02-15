using ClinicPOS.Application.DTOs;
using ClinicPOS.WebAPI.Controllers;
using FluentAssertions;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace ClinicPOS.Tests;

public class TenantIsolationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TenantIsolationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<string> AuthenticateAsync(string email, string password)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = password
        });

        // response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new System.Exception($"Login failed: {response.StatusCode} - {body}");
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result.Token;
    }

    [Fact]
    public async Task GetPatients_ShouldReturnOnlyTenantSpecificData()
    {
        // Arrange
        // Alpha Admin
        var tokenAlpha = await AuthenticateAsync("admin@alpha.com", "Password123!");
        var clientAlpha = _factory.CreateClient();
        clientAlpha.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenAlpha);

        // Beta Admin
        var tokenBeta = await AuthenticateAsync("admin@beta.com", "Password123!");
        var clientBeta = _factory.CreateClient();
        clientBeta.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenBeta);

        // Act
        var responseAlpha = await clientAlpha.GetAsync("/api/patients");
        var responseBeta = await clientBeta.GetAsync("/api/patients");

        // Assert
        responseAlpha.EnsureSuccessStatusCode();
        var patientsAlpha = await responseAlpha.Content.ReadFromJsonAsync<List<PatientDto>>();
        patientsAlpha.Should().NotBeNull();
        patientsAlpha.Should().OnlyContain(p => p.Name == "Alice"); // Alpha's patient

        responseBeta.EnsureSuccessStatusCode();
        var patientsBeta = await responseBeta.Content.ReadFromJsonAsync<List<PatientDto>>();
        patientsBeta.Should().NotBeNull();
        patientsBeta.Should().OnlyContain(p => p.Name == "Bob"); // Beta's patient
    }

    [Fact]
    public async Task GetPatientById_ShouldReturn404_WhenAccessingOtherTenantPatient()
    {
        // Arrange
        var tokenAlpha = await AuthenticateAsync("admin@alpha.com", "Password123!");
        var clientAlpha = _factory.CreateClient();
        clientAlpha.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenAlpha);

        // We need the ID of Bob (Beta's patient). In SeedUtilities it is a GUID but we don't know it here easily 
        // without querying or hardcoding in Seed.
        // Let's authenticate as Beta first to find Bob's ID.
        var tokenBeta = await AuthenticateAsync("admin@beta.com", "Password123!");
        var clientBeta = _factory.CreateClient();
        clientBeta.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenBeta);

        var responseListBeta = await clientBeta.GetFromJsonAsync<List<PatientDto>>("/api/patients");
        var bobId = responseListBeta[0].Id;

        // Act - Try to access Bob using Alpha's token
        var response = await clientAlpha.GetAsync($"/api/patients/{bobId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

// Helper class for Login response
public class LoginResponse
{
    public string Token { get; set; }
    public UserDto User { get; set; }
}

public class UserDto
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string Role { get; set; }
}
