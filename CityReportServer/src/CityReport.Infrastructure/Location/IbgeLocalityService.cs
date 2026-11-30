using System.Text.Json;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace CityReport.Infrastructure.Location;

public sealed class IbgeLocalityService(HttpClient http, IMemoryCache cache) : IIbgeLocalityService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    public async Task<IReadOnlyList<StateDto>> GetStatesAsync(CancellationToken cancellationToken) =>
        (await cache.GetOrCreateAsync("ibge:states", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            using var document = await FetchAsync("api/v1/localidades/estados?orderBy=nome", cancellationToken);
            return (IReadOnlyList<StateDto>)document.RootElement.EnumerateArray()
                .Select(item => new StateDto(
                    item.GetProperty("id").GetInt32().ToString(),
                    item.GetProperty("sigla").GetString() ?? string.Empty,
                    item.GetProperty("nome").GetString() ?? string.Empty))
                .ToList();
        }))!;

    public async Task<IReadOnlyList<MunicipalityDto>> GetMunicipalitiesAsync(string stateAcronym, CancellationToken cancellationToken) =>
        (await cache.GetOrCreateAsync($"ibge:municipalities:{stateAcronym}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheDuration;
            using var document = await FetchAsync($"api/v1/localidades/estados/{stateAcronym}/municipios?orderBy=nome", cancellationToken);
            return (IReadOnlyList<MunicipalityDto>)document.RootElement.EnumerateArray()
                .Select(item => new MunicipalityDto(
                    item.GetProperty("id").GetInt32().ToString(),
                    item.GetProperty("nome").GetString() ?? string.Empty))
                .ToList();
        }))!;

    private async Task<JsonDocument> FetchAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
            || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new ServiceUnavailableException("locality_provider_unavailable");
        }
    }
}
