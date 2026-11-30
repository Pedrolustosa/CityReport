using System.Net;
using System.Text.Json;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Infrastructure.Location;

public sealed class BrasilApiPostalCodeLookup(HttpClient http) : IPostalCodeLookup
{
    public async Task<AddressLookupDto?> LookupAsync(string postalCode, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync($"api/cep/v2/{postalCode}", cancellationToken);
            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var root = document.RootElement;

            double? latitude = null;
            double? longitude = null;
            if (root.TryGetProperty("location", out var location)
                && location.TryGetProperty("coordinates", out var coordinates))
            {
                if (coordinates.TryGetProperty("latitude", out var lat))
                {
                    latitude = lat.ReadNullableDouble();
                }

                if (coordinates.TryGetProperty("longitude", out var lon))
                {
                    longitude = lon.ReadNullableDouble();
                }
            }

            return new AddressLookupDto(
                root.GetProperty("cep").GetString() ?? postalCode,
                ReadString(root, "street"),
                ReadString(root, "neighborhood"),
                ReadString(root, "city"),
                ReadString(root, "state"),
                "BR",
                latitude,
                longitude);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or FormatException
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new ServiceUnavailableException("postal_code_provider_unavailable");
        }
    }

    private static string ReadString(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
}
