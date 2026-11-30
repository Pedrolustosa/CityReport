using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ReverseGeocode;

public sealed class ReverseGeocodeQueryHandler(IGeocodingService geocoding) : IQueryHandler<ReverseGeocodeQuery, PlaceDto>
{
    public async Task<PlaceDto> HandleAsync(ReverseGeocodeQuery request, CancellationToken cancellationToken) =>
        await geocoding.ReverseAsync(request.Latitude, request.Longitude, cancellationToken)
            ?? throw new NotFoundException("place_not_found");
}
