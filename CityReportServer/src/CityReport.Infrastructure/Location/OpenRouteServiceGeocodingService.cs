using System.Globalization;
using System.Net;
using System.Text.Json;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;
using CityReport.Application.Settings;
using Microsoft.Extensions.Options;

namespace CityReport.Infrastructure.Location;

public sealed class OpenRouteServiceGeocodingService(HttpClient http, IOptions<RoutingSettings> options) : IGeocodingService
{
    public async Task<IReadOnlyList<PlaceDto>> SearchAsync(string text, int limit, CancellationToken cancellationToken)
    {
        var url = $"geocode/search?api_key={Uri.EscapeDataString(options.Value.ApiKey)}&text={Uri.EscapeDataString(text)}&size={limit}";
        using var document = await FetchAsync(url, cancellationToken);
        return document.RootElement.GetProperty("features").EnumerateArray().Select(ToPlace).ToList();
    }

    public async Task<PlaceDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var url = string.Create(
            CultureInfo.InvariantCulture,
            $"geocode/reverse?api_key={Uri.EscapeDataString(options.Value.ApiKey)}&point.lon={longitude}&point.lat={latitude}&size=1");
        using var document = await FetchAsync(url, cancellationToken);
        return document.RootElement.GetProperty("features").EnumerateArray().Select(ToPlace).FirstOrDefault();
    }

    private static PlaceDto ToPlace(JsonElement feature)
    {
        var coordinates = feature.GetProperty("geometry").GetProperty("coordinates");
        var label = feature.GetProperty("properties").GetProperty("label").GetString() ?? string.Empty;
        return new PlaceDto(label, coordinates[1].GetDouble(), coordinates[0].GetDouble());
    }

    private async Task<JsonDocument> FetchAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(url, cancellationToken);
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new ServiceUnavailableException("routing_provider_not_configured");
            }

            response.EnsureSuccessStatusCode();
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or FormatException
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new ServiceUnavailableException("geocoding_provider_unavailable");
        }
    }
}
