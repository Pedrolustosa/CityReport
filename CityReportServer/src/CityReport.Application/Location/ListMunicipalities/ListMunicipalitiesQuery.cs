using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ListMunicipalities;

public sealed record ListMunicipalitiesQuery(string StateAcronym) : IQuery<IReadOnlyList<MunicipalityDto>>;
