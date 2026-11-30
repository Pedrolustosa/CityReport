using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Email;
using CityReport.Application.Interfaces.Identity;
using CityReport.Domain.Constants;

namespace CityReport.Application.Auth.Register;

public sealed class RegisterCommandHandler(
    IAccountService accounts,
    IConfirmationEmailService confirmationEmails,
    TimeProvider timeProvider) : ICommandHandler<RegisterCommand, RegisteredUserDto>
{
    public async Task<RegisteredUserDto> HandleAsync(RegisterCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var phone = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        var user = new CreateUserDto(
            request.Email.Trim().ToLowerInvariant(),
            request.DisplayName.Trim(),
            request.DateOfBirth,
            phone,
            now,
            now);

        var pending = await accounts.CreateUserAsync(user, request.Password, AppRoles.User, cancellationToken);
        await confirmationEmails.SendAsync(pending, EmailTemplates.AccountConfirmation, false, cancellationToken);
        return new RegisteredUserDto(pending.UserId, pending.Email);
    }
}
