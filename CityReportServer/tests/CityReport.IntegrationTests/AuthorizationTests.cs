using System.Net;
using System.Net.Http.Json;
using CityReport.API.Contracts.Responses.Auth;
using CityReport.API.Contracts.Responses.Dashboard;
using CityReport.API.Contracts.Responses.Roles;
using CityReport.IntegrationTests.Support;

namespace CityReport.IntegrationTests;

public class AuthorizationTests : IClassFixture<CityReportFactory>
{
    private readonly CityReportFactory factory;

    public AuthorizationTests(CityReportFactory factory)
    {
        this.factory = factory;
    }

    [Theory]
    [InlineData("/api/users")]
    [InlineData("/api/roles")]
    [InlineData("/api/dashboard/user-stats")]
    public async Task AdminEndpoints_AsRegularUser_ReturnForbidden(string url)
    {
        using var client = await factory.LoginAsync(CityReportFactory.UserEmail, CityReportFactory.UserPassword);

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UserStats_AsAdmin_ReturnsTotals()
    {
        using var client = await factory.LoginAsync(CityReportFactory.AdminEmail, CityReportFactory.AdminPassword);

        var stats = await client.GetFromJsonAsync<UserStatsResponse>("/api/dashboard/user-stats");

        Assert.True(stats!.Total >= 2);
        Assert.Equal(stats.Total, stats.Active + stats.Inactive + stats.Unconfirmed);
    }

    [Fact]
    public async Task Roles_AsAdmin_ListsAdminAndUser()
    {
        using var client = await factory.LoginAsync(CityReportFactory.AdminEmail, CityReportFactory.AdminPassword);

        var overview = await client.GetFromJsonAsync<RolesResponse>("/api/roles");

        Assert.Contains(overview!.Roles, role => role.Name == "Admin");
        Assert.Contains(overview.Roles, role => role.Name == "User");
    }

    [Fact]
    public async Task UpdateAdminRolePermissions_ReturnsUnprocessable()
    {
        using var client = await factory.LoginAsync(CityReportFactory.AdminEmail, CityReportFactory.AdminPassword);

        var response = await client.PutAsJsonAsync("/api/roles/Admin/permissions", new { permissions = new[] { "Profile.View" } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task DeactivateSelf_AsAdmin_ReturnsUnprocessable()
    {
        using var client = await factory.LoginAsync(CityReportFactory.AdminEmail, CityReportFactory.AdminPassword);
        var me = await client.GetFromJsonAsync<UserResponse>("/api/auth/me");

        var response = await client.PutAsJsonAsync($"/api/users/{me!.Id}/status", new { status = "Inactive" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }
}
