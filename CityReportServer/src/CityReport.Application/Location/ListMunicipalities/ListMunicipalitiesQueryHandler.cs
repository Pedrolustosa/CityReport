using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ListMunicipalities;

public sealed class ListMunicipalitiesQueryHandler(IIbgeLocalityService ibge) : IQueryHandler<ListMunicipalitiesQuery, IReadOnlyList<MunicipalityDto>>
{
    public Task<IReadOnlyList<MunicipalityDto>> HandleAsync(ListMunicipalitiesQuery request, CancellationToken cancellationToken) =>
        ibge.GetMunicipalitiesAsync(request.StateAcronym.Trim().ToUpperInvariant(), cancellationToken);
}
