using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Interfaces.Location;

public interface IGeocodingService
{
    Task<IReadOnlyList<PlaceDto>> SearchAsync(string text, int limit, CancellationToken cancellationToken);

    Task<PlaceDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken);
}
