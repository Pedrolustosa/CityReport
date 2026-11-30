using System.Net;
using System.Net.Http.Json;
using CityReport.API.Contracts.Requests.Location;
using CityReport.API.Contracts.Responses.Location;
using CityReport.IntegrationTests.Support;

namespace CityReport.IntegrationTests;

public class LocationTests : IClassFixture<CityReportFactory>
{
    private readonly CityReportFactory factory;

    public LocationTests(CityReportFactory factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task PostalCode_Known_ReturnsAddress()
    {
        using var client = await factory.LoginAsync(CityReportFactory.UserEmail, CityReportFactory.UserPassword);

        var address = await client.GetFromJsonAsync<AddressLookupResponse>("/api/location/cep/01001-000");

        Assert.Equal("São Paulo", address!.City);
    }

    [Fact]
    public async Task PostalCode_Unknown_ReturnsNotFound()
    {
        using var client = await factory.LoginAsync(CityReportFactory.UserEmail, CityReportFactory.UserPassword);

        var response = await client.GetAsync("/api/location/cep/99999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task States_ReturnsFakeIbgeList()
    {
        using var client = await factory.LoginAsync(CityReportFactory.UserEmail, CityReportFactory.UserPassword);

        var states = await client.GetFromJsonAsync<List<StateResponse>>("/api/location/states");

        Assert.Contains(states!, state => state.Acronym == "PE");
    }

    [Fact]
    public async Task Geocode_UsesDemoServiceInTestingEnvironment()
    {
        using var client = await factory.LoginAsync(CityReportFactory.UserEmail, CityReportFactory.UserPassword);

        var response = await client.PostAsJsonAsync("/api/location/geocode", new GeocodeRequest("Recife", 5));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var places = await response.Content.ReadFromJsonAsync<List<PlaceResponse>>();
        Assert.NotEmpty(places!);
    }

    [Fact]
    public async Task Location_WithoutToken_ReturnsUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/location/states");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
