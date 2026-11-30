using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<LoginResultDto>;
