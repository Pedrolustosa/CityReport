using System.Globalization;
using System.Text.Json;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Infrastructure.Location;

public sealed class NominatimGeocodingService(HttpClient http) : IGeocodingService
{
    public async Task<IReadOnlyList<PlaceDto>> SearchAsync(string text, int limit, CancellationToken cancellationToken)
    {
        var url = $"search?q={Uri.EscapeDataString(text)}&format=jsonv2&limit={limit}";
        using var document = await FetchAsync(url, cancellationToken);
        return document.RootElement.EnumerateArray()
            .Select(item => new PlaceDto(
                item.GetProperty("display_name").GetString() ?? string.Empty,
                item.GetProperty("lat").ReadDouble(),
                item.GetProperty("lon").ReadDouble()))
            .ToList();
    }

    public async Task<PlaceDto?> ReverseAsync(double latitude, double longitude, CancellationToken cancellationToken)
    {
        var url = string.Create(
            CultureInfo.InvariantCulture,
            $"reverse?lat={latitude}&lon={longitude}&format=jsonv2");
        using var document = await FetchAsync(url, cancellationToken);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || root.TryGetProperty("error", out _))
        {
            return null;
        }

        return new PlaceDto(
            root.GetProperty("display_name").GetString() ?? string.Empty,
            root.GetProperty("lat").ReadDouble(),
            root.GetProperty("lon").ReadDouble());
    }

    private async Task<JsonDocument> FetchAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(url, cancellationToken);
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
