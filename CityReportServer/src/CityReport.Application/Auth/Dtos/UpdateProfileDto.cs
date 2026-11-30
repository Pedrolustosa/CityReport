namespace CityReport.Application.Auth.Dtos;

public sealed record UpdateProfileDto(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    AddressDto? Address);
