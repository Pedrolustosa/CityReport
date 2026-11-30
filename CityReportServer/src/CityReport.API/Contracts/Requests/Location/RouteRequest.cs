using CityReport.Application.Enums;

namespace CityReport.API.Contracts.Requests.Location;

public sealed record RouteRequest(CoordinateRequest Origin, CoordinateRequest Destination, TransportMode Mode);
