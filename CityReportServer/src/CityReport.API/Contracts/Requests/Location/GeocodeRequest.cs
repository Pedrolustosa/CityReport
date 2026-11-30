namespace CityReport.API.Contracts.Requests.Location;

public sealed record GeocodeRequest(string Query, int? Limit);
