using System.Globalization;
using System.Text.Json;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;
using CityReport.Application.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CityReport.Infrastructure.Location;

public sealed class OsrmRoutingService(
    IHttpClientFactory httpClientFactory,
    IOptions<RoutingSettings> options,
    ILogger<OsrmRoutingService> logger) : IRoutingService
{
    public async Task<RouteDto> CalculateAsync(CoordinateDto origin, CoordinateDto destination, TransportMode mode, CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient(HttpClientNames.Osrm);
        if (client.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd(HttpClientNames.UserAgent);
        }

        var path = string.Create(
            CultureInfo.InvariantCulture,
            $"route/v1/driving/{origin.Longitude},{origin.Latitude};{destination.Longitude},{destination.Latitude}?overview=full&geometries=geojson");

        foreach (var baseUrl in ResolveBaseUrls())
        {
            try
            {
                using var response = await client.GetAsync(new Uri(new Uri(baseUrl), path), cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("OSRM host {Host} answered {Status}; trying the next host.", baseUrl, (int)response.StatusCode);
                    continue;
                }

                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                var root = document.RootElement;
                if (root.GetProperty("code").GetString() != "Ok")
                {
                    logger.LogWarning("OSRM host {Host} returned a non-Ok code; trying the next host.", baseUrl);
                    continue;
                }

                var route = root.GetProperty("routes")[0];
                var geometry = route.GetProperty("geometry").GetProperty("coordinates").EnumerateArray()
                    .Select(point => new CoordinateDto(point[1].GetDouble(), point[0].GetDouble()))
                    .ToList();

                return new RouteDto(route.GetProperty("distance").GetDouble(), route.GetProperty("duration").GetDouble(), geometry, mode);
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or InvalidOperationException or UriFormatException
                || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(ex, "OSRM host {Host} failed; trying the next host.", baseUrl);
            }
        }

        throw new ServiceUnavailableException("routing_provider_unavailable");
    }

    private IReadOnlyList<string> ResolveBaseUrls()
    {
        var settings = options.Value;
        var urls = settings.RoutingFallbackBaseUrls.Where(url => !string.IsNullOrWhiteSpace(url)).ToList();
        if (urls.Count == 0 && !string.IsNullOrWhiteSpace(settings.RoutingFallbackBaseUrl))
        {
            urls.Add(settings.RoutingFallbackBaseUrl);
        }

        return urls.Select(url => url.EndsWith('/') ? url : url + "/").ToList();
    }
}
