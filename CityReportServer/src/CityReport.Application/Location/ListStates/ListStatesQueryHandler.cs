using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ListStates;

public sealed class ListStatesQueryHandler(IIbgeLocalityService ibge) : IQueryHandler<ListStatesQuery, IReadOnlyList<StateDto>>
{
    public Task<IReadOnlyList<StateDto>> HandleAsync(ListStatesQuery request, CancellationToken cancellationToken) =>
        ibge.GetStatesAsync(cancellationToken);
}
