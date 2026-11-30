using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Domain.Enums;

namespace CityReport.Application.Users.SetUserStatus;

public sealed record SetUserStatusCommand(Guid UserId, UserStatus Status) : ICommand<UserDto>;
