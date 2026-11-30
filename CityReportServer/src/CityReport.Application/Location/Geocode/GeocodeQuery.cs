using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.Geocode;

public sealed record GeocodeQuery(string Query, int? Limit) : IQuery<IReadOnlyList<PlaceDto>>;
