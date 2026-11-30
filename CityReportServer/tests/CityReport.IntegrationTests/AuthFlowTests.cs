using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CityReport.API.Contracts.Requests.Auth;
using CityReport.API.Contracts.Responses.Auth;
using CityReport.IntegrationTests.Support;

namespace CityReport.IntegrationTests;

public class AuthFlowTests : IClassFixture<CityReportFactory>
{
    private readonly CityReportFactory factory;

    public AuthFlowTests(CityReportFactory factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task Register_ConfirmEmail_Login_FullFlow()
    {
        var client = factory.CreateClient();
        var email = $"flow-{Guid.NewGuid():N}@example.com";

        var register = await client.PostAsJsonAsync("/api/auth/register", ApiClientExtensions.NewRegistration(email));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        var beforeConfirm = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Str0ng!Pass#1"));
        Assert.Equal(HttpStatusCode.Forbidden, beforeConfirm.StatusCode);

        var message = Assert.Single(factory.Emails.Messages, m => m.To == email);
        var (userId, token) = message.ExtractConfirmation();
        var confirm = await client.PostAsJsonAsync("/api/auth/confirm-email", new ConfirmEmailRequest(userId, token));
        Assert.Equal(HttpStatusCode.NoContent, confirm.StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Str0ng!Pass#1"));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.True(body!.User.EmailConfirmed);
        Assert.Contains("User", body.User.Roles);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflictProblemDetails()
    {
        var client = factory.CreateClient();
        var email = $"dup-{Guid.NewGuid():N}@example.com";
        await client.PostAsJsonAsync("/api/auth/register", ApiClientExtensions.NewRegistration(email));

        var second = await client.PostAsJsonAsync("/api/auth/register", ApiClientExtensions.NewRegistration(email));

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        using var document = JsonDocument.Parse(await second.Content.ReadAsStringAsync());
        Assert.False(string.IsNullOrEmpty(document.RootElement.GetProperty("code").GetString()));
        Assert.True(document.RootElement.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task Register_WeakPassword_ReturnsValidationErrorsKeyedByCamelCaseField()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            ApiClientExtensions.NewRegistration($"weak-{Guid.NewGuid():N}@example.com", "weak"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("validation_failed", document.RootElement.GetProperty("code").GetString());
        Assert.True(document.RootElement.GetProperty("errors").TryGetProperty("password", out _));
    }

    [Fact]
    public async Task Login_SeededUser_ReturnsTokenAndPermissions()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(CityReportFactory.UserEmail, CityReportFactory.UserPassword));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body!.AccessToken));
        Assert.NotEmpty(body.User.Permissions);
    }

    [Fact]
    public async Task Me_WithoutToken_ReturnsUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProfile_WithAddress_PersistsAndReturnsAddress()
    {
        using var client = await factory.LoginAsync(CityReportFactory.UserEmail, CityReportFactory.UserPassword);
        var address = new AddressRequest("01001000", "Praça da Sé", "100", null, "Sé", "São Paulo", "SP", "BR", null, null, null, null);

        var update = await client.PutAsJsonAsync(
            "/api/auth/me",
            new UpdateProfileRequest("Updated Name", new DateOnly(1995, 1, 1), null, null, address));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var me = await client.GetFromJsonAsync<UserResponse>("/api/auth/me");
        Assert.Equal("Updated Name", me!.DisplayName);
        Assert.Equal("São Paulo", me.Address!.City);
    }

    [Fact]
    public async Task Login_ThreeWrongPasswords_LocksAccountThenRateLimits()
    {
        var client = factory.CreateClient();
        var email = $"lock-{Guid.NewGuid():N}@example.com";
        await client.PostAsJsonAsync("/api/auth/register", ApiClientExtensions.NewRegistration(email));
        var (userId, token) = factory.Emails.Messages.Single(m => m.To == email).ExtractConfirmation();
        await client.PostAsJsonAsync("/api/auth/confirm-email", new ConfirmEmailRequest(userId, token));

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Wrong!Pass#999"));
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, statuses[0]);
        Assert.Equal(HttpStatusCode.Unauthorized, statuses[1]);
        Assert.Equal(HttpStatusCode.Forbidden, statuses[2]);
        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[3]);
    }
}
