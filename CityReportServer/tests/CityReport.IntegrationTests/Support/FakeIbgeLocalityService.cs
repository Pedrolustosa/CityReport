using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.IntegrationTests.Support;

public sealed class FakeIbgeLocalityService : IIbgeLocalityService
{
    public Task<IReadOnlyList<StateDto>> GetStatesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<StateDto>>([new StateDto("26", "PE", "Pernambuco"), new StateDto("35", "SP", "São Paulo")]);

    public Task<IReadOnlyList<MunicipalityDto>> GetMunicipalitiesAsync(string stateAcronym, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<MunicipalityDto>>([new MunicipalityDto("2611606", "Recife")]);
}
