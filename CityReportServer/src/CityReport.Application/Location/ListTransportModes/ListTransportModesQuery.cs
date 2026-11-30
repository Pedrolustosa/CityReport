using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ListTransportModes;

public sealed record ListTransportModesQuery : IQuery<IReadOnlyList<TransportModeDto>>;
