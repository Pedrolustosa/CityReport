using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.Application.Auth.UpdateProfile;

public sealed class UpdateProfileCommandHandler(ICurrentUser currentUser, IUserService users) : ICommandHandler<UpdateProfileCommand, UserDto>
{
    public Task<UserDto> HandleAsync(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var phone = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        var picture = string.IsNullOrWhiteSpace(request.ProfilePictureUrl) ? null : request.ProfilePictureUrl.Trim();
        var profile = new UpdateProfileDto(request.DisplayName.Trim(), request.DateOfBirth, phone, picture, request.Address);
        return users.UpdateProfileAsync(currentUser.GetUserId(), profile, cancellationToken);
    }
}
