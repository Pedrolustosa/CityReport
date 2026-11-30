using CityReport.Application.Common;
using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.Application.Auth.ConfirmEmail;

public sealed record ConfirmEmailCommand(Guid UserId, string Token) : ICommand<Unit>;
