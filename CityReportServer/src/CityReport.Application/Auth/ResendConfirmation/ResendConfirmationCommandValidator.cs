using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Auth.ResendConfirmation;

public sealed class ResendConfirmationCommandValidator : AbstractValidator<ResendConfirmationCommand>
{
    public ResendConfirmationCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Email).ValidEmail();
    }
}
