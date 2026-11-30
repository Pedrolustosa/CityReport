using CityReport.Application.Enums;

namespace CityReport.API.Contracts.Responses.Location;

public sealed record RouteResponse(double DistanceMeters, double DurationSeconds, IReadOnlyList<CoordinateResponse> Geometry, TransportMode Mode);
