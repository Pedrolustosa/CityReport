using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Auth.GetCurrentUser;

public sealed record GetCurrentUserQuery : IQuery<UserDto>;
