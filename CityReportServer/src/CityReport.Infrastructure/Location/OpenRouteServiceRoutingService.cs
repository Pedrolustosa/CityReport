using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Infrastructure.Location;

public sealed class OpenRouteServiceRoutingService(HttpClient http) : IRoutingService
{
    public async Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken)
    {
        var body = new
        {
            coordinates = new[]
            {
                new[] { origin.Longitude, origin.Latitude },
                new[] { destination.Longitude, destination.Latitude }
            }
        };

        try
        {
            using var response = await http.PostAsJsonAsync("v2/directions/driving-car/geojson", body, cancellationToken);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new ServiceUnavailableException("routing_provider_not_configured");
            }

            response.EnsureSuccessStatusCode();
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var feature = document.RootElement.GetProperty("features")[0];
            var summary = feature.GetProperty("properties").GetProperty("summary");
            var geometry = feature.GetProperty("geometry").GetProperty("coordinates").EnumerateArray()
                .Select(point => new CoordinateDto(point[1].GetDouble(), point[0].GetDouble()))
                .ToList();

            return new RouteDto(summary.GetProperty("distance").GetDouble(), summary.GetProperty("duration").GetDouble(), geometry, mode);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new ServiceUnavailableException("routing_provider_unavailable");
        }
    }
}
