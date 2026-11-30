using CityReport.Application.Common;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Auth.ResendConfirmation;

public sealed record ResendConfirmationCommand(string Email) : ICommand<Unit>;
