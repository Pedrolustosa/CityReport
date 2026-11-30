namespace CityReport.Application.Auth.Dtos;

public sealed record CreateUserDto(
    string Email,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    DateTime TermsAcceptedAt,
    DateTime PrivacyPolicyAcceptedAt);
