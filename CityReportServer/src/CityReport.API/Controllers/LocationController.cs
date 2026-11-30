using CityReport.API.Contracts.Requests.Location;
using CityReport.API.Contracts.Responses.Location;
using CityReport.API.Mapping;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.GetPostalCode;
using CityReport.Application.Location.ListMunicipalities;
using CityReport.Application.Location.ListStates;
using CityReport.Application.Location.ListTransportModes;
using CityReport.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CityReport.API.Controllers;

[ApiController]
[Route("api/location")]
public sealed class LocationController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("cep/{postalCode}")]
    [Authorize(Policy = AppPermissions.Location.Search)]
    public async Task<ActionResult<AddressLookupResponse>> GetPostalCode(string postalCode, CancellationToken cancellationToken)
    {
        var address = await dispatcher.QueryAsync(new GetPostalCodeQuery(postalCode), cancellationToken);
        return Ok(address.ToResponse());
    }

    [HttpGet("states")]
    [Authorize(Policy = AppPermissions.Location.Search)]
    public async Task<ActionResult<IReadOnlyList<StateResponse>>> ListStates(CancellationToken cancellationToken)
    {
        var states = await dispatcher.QueryAsync(new ListStatesQuery(), cancellationToken);
        return Ok(states.Select(state => state.ToResponse()).ToList());
    }

    [HttpGet("states/{stateAcronym}/municipalities")]
    [Authorize(Policy = AppPermissions.Location.Search)]
    public async Task<ActionResult<IReadOnlyList<MunicipalityResponse>>> ListMunicipalities(string stateAcronym, CancellationToken cancellationToken)
    {
        var municipalities = await dispatcher.QueryAsync(new ListMunicipalitiesQuery(stateAcronym), cancellationToken);
        return Ok(municipalities.Select(municipality => municipality.ToResponse()).ToList());
    }

    [HttpPost("geocode")]
    [Authorize(Policy = AppPermissions.Location.Search)]
    public async Task<ActionResult<IReadOnlyList<PlaceResponse>>> Geocode(GeocodeRequest request, CancellationToken cancellationToken)
    {
        var places = await dispatcher.QueryAsync(request.ToQuery(), cancellationToken);
        return Ok(places.Select(place => place.ToResponse()).ToList());
    }

    [HttpPost("reverse-geocode")]
    [Authorize(Policy = AppPermissions.Location.Search)]
    public async Task<ActionResult<PlaceResponse>> ReverseGeocode(ReverseGeocodeRequest request, CancellationToken cancellationToken)
    {
        var place = await dispatcher.QueryAsync(request.ToQuery(), cancellationToken);
        return Ok(place.ToResponse());
    }

    [HttpPost("routes")]
    [Authorize(Policy = AppPermissions.Location.Route)]
    public async Task<ActionResult<RouteResponse>> CalculateRoute(RouteRequest request, CancellationToken cancellationToken)
    {
        var route = await dispatcher.QueryAsync(request.ToQuery(), cancellationToken);
        return Ok(route.ToResponse());
    }

    [HttpGet("transport-modes")]
    [Authorize(Policy = AppPermissions.Location.View)]
    public async Task<ActionResult<IReadOnlyList<TransportModeResponse>>> ListTransportModes(CancellationToken cancellationToken)
    {
        var modes = await dispatcher.QueryAsync(new ListTransportModesQuery(), cancellationToken);
        return Ok(modes.Select(mode => mode.ToResponse()).ToList());
    }
}
