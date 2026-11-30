using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.Application.Auth.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(ICurrentUser currentUser, IUserService users) : IQueryHandler<GetCurrentUserQuery, UserDto>
{
    public async Task<UserDto> HandleAsync(GetCurrentUserQuery request, CancellationToken cancellationToken) =>
        await users.GetByIdAsync(currentUser.GetUserId(), cancellationToken)
            ?? throw new NotFoundException("user_not_found");
}
