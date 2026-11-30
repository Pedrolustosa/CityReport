namespace CityReport.API.Contracts.Responses.Auth;

public sealed record AddressResponse(
    string PostalCode,
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string Country,
    string? IbgeStateCode,
    string? IbgeMunicipalityCode,
    double? Latitude,
    double? Longitude);
