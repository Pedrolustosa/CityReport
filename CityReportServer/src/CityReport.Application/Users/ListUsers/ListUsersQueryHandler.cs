using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.Application.Users.ListUsers;

public sealed class ListUsersQueryHandler(IUserService users) : IQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    public Task<IReadOnlyList<UserDto>> HandleAsync(ListUsersQuery request, CancellationToken cancellationToken) =>
        users.ListAsync(cancellationToken);
}
