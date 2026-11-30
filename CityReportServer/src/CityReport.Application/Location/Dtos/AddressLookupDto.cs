namespace CityReport.Application.Location.Dtos;

public sealed record AddressLookupDto(
    string PostalCode,
    string Street,
    string Neighborhood,
    string City,
    string State,
    string Country,
    double? Latitude,
    double? Longitude);
