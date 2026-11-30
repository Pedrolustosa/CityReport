using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ListStates;

public sealed record ListStatesQuery : IQuery<IReadOnlyList<StateDto>>;
