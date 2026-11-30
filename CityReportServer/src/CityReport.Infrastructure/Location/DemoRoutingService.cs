using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Infrastructure.Location;

public sealed class DemoRoutingService : IRoutingService
{
    private const double AverageSpeedMetersPerSecond = 13.9;

    public Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken)
    {
        var distance = GeoMath.HaversineMeters(origin.Latitude, origin.Longitude, destination.Latitude, destination.Longitude);
        var route = new RouteDto(distance, distance / AverageSpeedMetersPerSecond, [origin, destination], mode);
        return Task.FromResult(route);
    }
}
