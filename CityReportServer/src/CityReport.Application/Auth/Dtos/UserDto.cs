using CityReport.Domain.Enums;

namespace CityReport.Application.Auth.Dtos;

public sealed record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    UserStatus Status,
    bool EmailConfirmed,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? TermsAcceptedAt,
    DateTime? PrivacyPolicyAcceptedAt,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    AddressDto? Address);
