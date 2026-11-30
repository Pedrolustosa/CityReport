using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Auth.ConfirmEmail;

public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.UserId).NotEmpty().WithErrorCode(ValidationCodes.Required);
        RuleFor(x => x.Token).RequiredText(2048);
    }
}
