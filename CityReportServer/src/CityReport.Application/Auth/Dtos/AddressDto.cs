namespace CityReport.Application.Auth.Dtos;

public sealed record AddressDto(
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
