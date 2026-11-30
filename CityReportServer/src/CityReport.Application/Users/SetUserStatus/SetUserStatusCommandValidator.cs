using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Users.SetUserStatus;

public sealed class SetUserStatusCommandValidator : AbstractValidator<SetUserStatusCommand>
{
    public SetUserStatusCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithErrorCode(ValidationCodes.Required);
        RuleFor(x => x.Status).IsInEnum().WithErrorCode(ValidationCodes.InvalidFormat);
    }
}
