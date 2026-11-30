using CityReport.Domain.Enums;

namespace CityReport.API.Contracts.Responses.Auth;

public sealed record UserResponse(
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
    AddressResponse? Address);
