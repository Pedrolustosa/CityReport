using CityReport.Application.Enums;

namespace CityReport.Application.Location.Dtos;

public sealed record RouteDto(double DistanceMeters, double DurationSeconds, IReadOnlyList<CoordinateDto> Geometry, TransportMode Mode);
