using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.Geocode;

public sealed class GeocodeQueryHandler(IGeocodingService geocoding) : IQueryHandler<GeocodeQuery, IReadOnlyList<PlaceDto>>
{
    public Task<IReadOnlyList<PlaceDto>> HandleAsync(GeocodeQuery request, CancellationToken cancellationToken) =>
        geocoding.SearchAsync(request.Query.Trim(), request.Limit ?? 5, cancellationToken);
}
