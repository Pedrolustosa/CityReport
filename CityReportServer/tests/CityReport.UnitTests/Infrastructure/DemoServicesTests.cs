using CityReport.Application.Enums;
using CityReport.Application.Location.Dtos;
using CityReport.Infrastructure.Location;

namespace CityReport.UnitTests.Infrastructure;

public class DemoServicesTests
{
    [Fact]
    public async Task SearchAsync_KnownCity_ReturnsMatchingPlaces()
    {
        var places = await new DemoGeocodingService().SearchAsync("Recife", 5, CancellationToken.None);

        Assert.NotEmpty(places);
        Assert.All(places, place => Assert.Contains("Recife", place.Label));
    }

    [Fact]
    public async Task SearchAsync_UnknownText_ReturnsEmptyList()
    {
        var places = await new DemoGeocodingService().SearchAsync("zzzzzz", 5, CancellationToken.None);

        Assert.Empty(places);
    }

    [Fact]
    public async Task ReverseAsync_AnyCoordinate_ReturnsPlaceAtRequestedPoint()
    {
        var place = await new DemoGeocodingService().ReverseAsync(-8.06, -34.87, CancellationToken.None);

        Assert.NotNull(place);
        Assert.Equal(-8.06, place.Latitude);
        Assert.Equal(-34.87, place.Longitude);
    }

    [Fact]
    public async Task CalculateAsync_TwoPoints_ReturnsPositiveDistanceAndDuration()
    {
        var route = await new DemoRoutingService().CalculateAsync(
            new CoordinateDto(-8.05, -34.88),
            new CoordinateDto(-8.06, -34.87),
            TransportMode.Car,
            CancellationToken.None);

        Assert.True(route.DistanceMeters > 0);
        Assert.True(route.DurationSeconds > 0);
        Assert.Equal(2, route.Geometry.Count);
    }
}
