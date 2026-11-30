using CityReport.Application.Common;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Email;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.Application.Auth.ResendConfirmation;

public sealed class ResendConfirmationCommandHandler(
    IAccountService accounts,
    IConfirmationEmailService confirmationEmails) : ICommandHandler<ResendConfirmationCommand, Unit>
{
    public async Task<Unit> HandleAsync(ResendConfirmationCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var pending = await accounts.FindPendingConfirmationAsync(email, cancellationToken);
        if (pending is not null)
        {
            await confirmationEmails.SendAsync(pending, EmailTemplates.ResendConfirmation, true, cancellationToken);
        }

        return Unit.Value;
    }
}
