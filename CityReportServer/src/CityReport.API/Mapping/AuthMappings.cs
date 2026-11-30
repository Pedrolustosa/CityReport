using CityReport.API.Contracts.Requests.Auth;
using CityReport.API.Contracts.Responses.Auth;
using CityReport.Application.Auth.ConfirmEmail;
using CityReport.Application.Auth.Dtos;
using CityReport.Application.Auth.Login;
using CityReport.Application.Auth.Register;
using CityReport.Application.Auth.ResendConfirmation;
using CityReport.Application.Auth.UpdateProfile;

namespace CityReport.API.Mapping;

public static class AuthMappings
{
    public static RegisterCommand ToCommand(this RegisterRequest request) =>
        new(request.Email, request.Password, request.DisplayName, request.DateOfBirth, request.PhoneNumber, request.AcceptTerms, request.AcceptPrivacyPolicy);

    public static LoginCommand ToCommand(this LoginRequest request) =>
        new(request.Email, request.Password);

    public static ConfirmEmailCommand ToCommand(this ConfirmEmailRequest request) =>
        new(request.UserId, request.Token);

    public static ResendConfirmationCommand ToCommand(this ResendConfirmationRequest request) =>
        new(request.Email);

    public static UpdateProfileCommand ToCommand(this UpdateProfileRequest request) =>
        new(request.DisplayName, request.DateOfBirth, request.PhoneNumber, request.ProfilePictureUrl, request.Address?.ToDto());

    public static AddressDto ToDto(this AddressRequest request) =>
        new(request.PostalCode, request.Street, request.Number, request.Complement, request.Neighborhood, request.City, request.State, request.Country, request.IbgeStateCode, request.IbgeMunicipalityCode, request.Latitude, request.Longitude);

    public static AddressResponse ToResponse(this AddressDto dto) =>
        new(dto.PostalCode, dto.Street, dto.Number, dto.Complement, dto.Neighborhood, dto.City, dto.State, dto.Country, dto.IbgeStateCode, dto.IbgeMunicipalityCode, dto.Latitude, dto.Longitude);

    public static UserResponse ToResponse(this UserDto dto) =>
        new(
            dto.Id,
            dto.Email,
            dto.DisplayName,
            dto.DateOfBirth,
            dto.PhoneNumber,
            dto.ProfilePictureUrl,
            dto.Status,
            dto.EmailConfirmed,
            dto.CreatedAtUtc,
            dto.UpdatedAtUtc,
            dto.TermsAcceptedAt,
            dto.PrivacyPolicyAcceptedAt,
            dto.Roles,
            dto.Permissions,
            dto.Address?.ToResponse());

    public static LoginResponse ToResponse(this LoginResultDto dto) =>
        new(dto.AccessToken, dto.ExpiresAtUtc, dto.User.ToResponse());
}
