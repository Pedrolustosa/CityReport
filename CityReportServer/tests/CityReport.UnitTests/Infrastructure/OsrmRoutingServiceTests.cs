using System.Net;
using System.Text;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Enums;
using CityReport.Application.Location.Dtos;
using CityReport.Application.Settings;
using CityReport.Infrastructure.Location;
using CityReport.UnitTests.Support;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace CityReport.UnitTests.Infrastructure;

public class OsrmRoutingServiceTests
{
    private const string GeoJson =
        """{"code":"Ok","routes":[{"distance":1500.5,"duration":240.25,"geometry":{"type":"LineString","coordinates":[[-34.88,-8.05],[-34.875,-8.055],[-34.87,-8.06]]}}]}""";

    private static readonly CoordinateDto Origin = new(-8.05, -34.88);
    private static readonly CoordinateDto Destination = new(-8.06, -34.87);

    private static OsrmRoutingService CreateService(StubHttpMessageHandler handler) =>
        new(
            new StubHttpClientFactory(handler),
            Options.Create(new RoutingSettings
            {
                RoutingFallbackBaseUrls = ["https://first.example/", "https://second.example/routed-car/"]
            }),
            NullLogger<OsrmRoutingService>.Instance);

    private static HttpResponseMessage Json(string body) =>
        new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task CalculateAsync_GeoJsonResponse_MapsLongitudeLatitudeToCoordinates()
    {
        var handler = new StubHttpMessageHandler(_ => Json(GeoJson));

        var route = await CreateService(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None);

        Assert.Equal(1500.5, route.DistanceMeters);
        Assert.Equal(240.25, route.DurationSeconds);
        Assert.Equal(3, route.Geometry.Count);
        Assert.Equal(-8.05, route.Geometry[0].Latitude);
        Assert.Equal(-34.88, route.Geometry[0].Longitude);
    }

    [Fact]
    public async Task CalculateAsync_FirstHostForbidden_UsesSecondHost()
    {
        var handler = new StubHttpMessageHandler(request =>
            request.RequestUri!.Host == "first.example"
                ? new HttpResponseMessage(HttpStatusCode.Forbidden)
                : Json(GeoJson));

        var route = await CreateService(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None);

        Assert.Equal(3, route.Geometry.Count);
        Assert.Equal(2, handler.Requests.Count);
        Assert.Equal("first.example", handler.Requests[0].RequestUri!.Host);
        Assert.StartsWith("/routed-car/route/v1/driving/", handler.Requests[1].RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task CalculateAsync_AllHostsFail_ThrowsRoutingProviderUnavailable()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var exception = await Assert.ThrowsAsync<ServiceUnavailableException>(
            () => CreateService(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None));

        Assert.Equal("routing_provider_unavailable", exception.Code);
    }

    [Fact]
    public async Task CalculateAsync_AnyRequest_SendsNonEmptyUserAgentAndFullGeoJsonOverview()
    {
        var handler = new StubHttpMessageHandler(_ => Json(GeoJson));

        await CreateService(handler).CalculateAsync(Origin, Destination, TransportMode.Car, CancellationToken.None);

        var request = handler.Requests.Single();
        Assert.NotEmpty(request.Headers.UserAgent);
        Assert.Contains("overview=full", request.RequestUri!.Query);
        Assert.Contains("geometries=geojson", request.RequestUri.Query);
    }
}
