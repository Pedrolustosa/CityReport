using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Infrastructure.Location;

public sealed class DemoGeocodingService : IGeocodingService
{
    private static readonly PlaceDto[] Places =
    [
        new("Praça da Sé, São Paulo, SP, Brazil", -23.5505, -46.6333),
        new("Avenida Paulista, São Paulo, SP, Brazil", -23.5614, -46.6559),
        new("Cristo Redentor, Rio de Janeiro, RJ, Brazil", -22.9519, -43.2105),
        new("Marco Zero, Recife, PE, Brazil", -8.0631, -34.8711),
        new("Mercado Ver-o-Peso, Belém, PA, Brazil", -1.4558, -48.5039),
        new("Praça dos Três Poderes, Brasília, DF, Brazil", -15.7998, -47.8645),
        new("Pelourinho, Salvador, BA, Brazil", -12.9714, -38.5124),
        new("Times Square, New York, NY, USA", 40.7580, -73.9855),
        new("Eiffel Tower, Paris, France", 48.8584, 2.2945)
    ];

    public Task<IReadOnlyList<PlaceDto>> SearchAsync(string text, int limit, CancellationToken cancellationToken)
    {
        IReadOnlyList<PlaceDto> result = Places
            .Where(place => place.Label.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Take(limit)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<PlaceDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var nearest = Places
            .OrderBy(place => GeoMath.HaversineMeters(latitude, longitude, place.Latitude, place.Longitude))
            .First();
        return Task.FromResult<PlaceDto?>(nearest with { Latitude = latitude, Longitude = longitude });
    }
}
