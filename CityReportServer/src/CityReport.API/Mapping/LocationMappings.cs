using CityReport.API.Contracts.Requests.Location;
using CityReport.API.Contracts.Responses.Location;
using CityReport.Application.Location.CalculateRoute;
using CityReport.Application.Location.Dtos;
using CityReport.Application.Location.Geocode;
using CityReport.Application.Location.ReverseGeocode;

namespace CityReport.API.Mapping;

public static class LocationMappings
{
    public static GeocodeQuery ToQuery(this GeocodeRequest request) =>
        new(request.Query, request.Limit);

    public static ReverseGeocodeQuery ToQuery(this ReverseGeocodeRequest request) =>
        new(request.Latitude, request.Longitude);

    public static CalculateRouteQuery ToQuery(this RouteRequest request) =>
        new(request.Origin?.ToDto()!, request.Destination?.ToDto()!, request.Mode);

    public static CoordinateDto ToDto(this CoordinateRequest request) =>
        new(request.Latitude, request.Longitude);

    public static AddressLookupResponse ToResponse(this AddressLookupDto dto) =>
        new(dto.PostalCode, dto.Street, dto.Neighborhood, dto.City, dto.State, dto.Country, dto.Latitude, dto.Longitude);

    public static StateResponse ToResponse(this StateDto dto) =>
        new(dto.Code, dto.Acronym, dto.Name);

    public static MunicipalityResponse ToResponse(this MunicipalityDto dto) =>
        new(dto.Code, dto.Name);

    public static PlaceResponse ToResponse(this PlaceDto dto) =>
        new(dto.Label, dto.Latitude, dto.Longitude);

    public static RouteResponse ToResponse(this RouteDto dto) =>
        new(
            dto.DistanceMeters,
            dto.DurationSeconds,
            dto.Geometry.Select(point => new CoordinateResponse(point.Latitude, point.Longitude)).ToList(),
            dto.Mode);

    public static TransportModeResponse ToResponse(this TransportModeDto dto) =>
        new(dto.Mode, dto.Supported);
}
