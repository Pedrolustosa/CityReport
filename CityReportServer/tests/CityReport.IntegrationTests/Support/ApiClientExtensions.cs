using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Web;
using CityReport.API.Contracts.Requests.Auth;
using CityReport.API.Contracts.Responses.Auth;

namespace CityReport.IntegrationTests.Support;

public static class ApiClientExtensions
{
    public static async Task<HttpClient> LoginAsync(this CityReportFactory factory, string email, string password)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.AccessToken);
        return client;
    }

    public static RegisterRequest NewRegistration(string email, string password = "Str0ng!Pass#1") => new(
        email,
        password,
        "Test Person",
        new DateOnly(1990, 5, 20),
        "+5581999990000",
        true,
        true);

    public static (Guid UserId, string Token) ExtractConfirmation(this CapturedEmail email)
    {
        var link = Regex.Match(email.HtmlBody, @"href=""([^""]+)""").Groups[1].Value.Replace("&amp;", "&");
        var query = HttpUtility.ParseQueryString(new Uri(link).Query);
        return (Guid.Parse(query["userId"]!), query["token"]!);
    }
}
