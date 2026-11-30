using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Interfaces.Location;

public interface IIbgeLocalityService
{
    Task<IReadOnlyList<StateDto>> GetStatesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<MunicipalityDto>> GetMunicipalitiesAsync(string stateAcronym, CancellationToken cancellationToken);
}
