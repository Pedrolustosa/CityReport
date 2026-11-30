namespace CityReport.API.Contracts.Responses.Location;

public sealed record AddressLookupResponse(
    string PostalCode,
    string Street,
    string Neighborhood,
    string City,
    string State,
    string Country,
    double? Latitude,
    double? Longitude);
