namespace CityReport.API.Contracts.Responses.Auth;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc, UserResponse User);
