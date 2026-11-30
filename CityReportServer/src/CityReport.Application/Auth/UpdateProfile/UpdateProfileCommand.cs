using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Auth.UpdateProfile;

public sealed record UpdateProfileCommand(
    string DisplayName,
    DateOnly? DateOfBirth,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    AddressDto? Address) : ICommand<UserDto>;
