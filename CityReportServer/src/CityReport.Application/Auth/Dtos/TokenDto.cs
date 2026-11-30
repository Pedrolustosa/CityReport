namespace CityReport.Application.Auth.Dtos;

public sealed record TokenDto(string AccessToken, DateTime ExpiresAtUtc);
