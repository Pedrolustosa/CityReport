using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.CalculateRoute;

public sealed record CalculateRouteQuery(CoordinateDto Origin, CoordinateDto Destination, TransportMode Mode) : IQuery<RouteDto>;
