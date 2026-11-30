using CityReport.Application.Enums;

namespace CityReport.Application.Location.Dtos;

public sealed record TransportModeDto(TransportMode Mode, bool Supported);
