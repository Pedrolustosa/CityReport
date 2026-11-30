using CityReport.Application.Enums;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Interfaces.Location;

public interface IRoutingService
{
    Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken);
}
