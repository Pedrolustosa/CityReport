namespace CityReport.API.Contracts.Requests.Auth;

public sealed record UpdateProfileRequest(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    AddressRequest? Address);
