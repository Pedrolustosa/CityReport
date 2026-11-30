using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Auth.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).NotEmpty().WithErrorCode(ValidationCodes.Required)
            .MaximumLength(128).WithErrorCode(ValidationCodes.TooLong);
    }
}
