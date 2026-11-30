using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Users.ListUsers;

public sealed record ListUsersQuery : IQuery<IReadOnlyList<UserDto>>;
