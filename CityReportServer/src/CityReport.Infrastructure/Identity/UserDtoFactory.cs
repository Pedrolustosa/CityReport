using CityReport.Application.Auth.Dtos;
using CityReport.Domain.Entities;

namespace CityReport.Infrastructure.Identity;

public static class UserDtoFactory
{
    public static UserDto Create(ApplicationUser user, UserAccess access, UserAddress? address) =>
        new(
            user.Id,
            user.Email ?? string.Empty,
            user.DisplayName,
            user.DateOfBirth,
            user.PhoneNumber,
            user.ProfilePictureUrl,
            user.Status,
            user.EmailConfirmed,
            user.CreatedAtUtc,
            user.UpdatedAtUtc,
            user.TermsAcceptedAt,
            user.PrivacyPolicyAcceptedAt,
            access.Roles,
            access.Permissions,
            address is null ? null : ToDto(address));

    private static AddressDto ToDto(UserAddress address) =>
        new(
            address.PostalCode,
            address.Street,
            address.Number,
            address.Complement,
            address.Neighborhood,
            address.City,
            address.State,
            address.Country,
            address.IbgeStateCode,
            address.IbgeMunicipalityCode,
            address.Latitude,
            address.Longitude);
}
