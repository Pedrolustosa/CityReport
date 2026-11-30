namespace CityReport.Application.Auth.Dtos;

public sealed record LoginResultDto(string AccessToken, DateTime ExpiresAtUtc, UserDto User);
