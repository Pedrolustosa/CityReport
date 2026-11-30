using CityReport.Application.Enums;

namespace CityReport.API.Contracts.Responses.Location;

public sealed record TransportModeResponse(TransportMode Mode, bool Supported);
