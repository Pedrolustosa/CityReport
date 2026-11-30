using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;
using CityReport.Domain.Enums;

namespace CityReport.Application.Users.SetUserStatus;

public sealed class SetUserStatusCommandHandler(ICurrentUser currentUser, IUserService users) : ICommandHandler<SetUserStatusCommand, UserDto>
{
    public Task<UserDto> HandleAsync(SetUserStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.Status == UserStatus.Inactive && request.UserId == currentUser.GetUserId())
        {
            throw new DomainException("cannot_deactivate_self");
        }

        return users.SetStatusAsync(request.UserId, request.Status, cancellationToken);
    }
}
