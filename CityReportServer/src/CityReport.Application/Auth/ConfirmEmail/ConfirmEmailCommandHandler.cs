using CityReport.Application.Common;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.Application.Auth.ConfirmEmail;

public sealed class ConfirmEmailCommandHandler(IAccountService accounts) : ICommandHandler<ConfirmEmailCommand, Unit>
{
    public async Task<Unit> HandleAsync(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        await accounts.ConfirmEmailAsync(request.UserId, request.Token, cancellationToken);
        return Unit.Value;
    }
}
