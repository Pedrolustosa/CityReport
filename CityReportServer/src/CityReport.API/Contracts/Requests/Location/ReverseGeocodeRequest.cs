namespace CityReport.API.Contracts.Requests.Location;

public sealed record ReverseGeocodeRequest(double Latitude, double Longitude);
