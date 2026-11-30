using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Auth.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(TimeProvider timeProvider)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.DisplayName).RequiredText(100)
            .MinimumLength(2).WithErrorCode(ValidationCodes.TooShort);
        RuleFor(x => x.DateOfBirth)
            .NotNull().WithErrorCode(ValidationCodes.Required)
            .Must(date => IsPlausibleBirthDate(date, timeProvider)).WithErrorCode(ValidationCodes.OutOfRange);
        RuleFor(x => x.PhoneNumber).ValidPhone();
        RuleFor(x => x.AcceptTerms).Equal(true).WithErrorCode(ValidationCodes.MustAccept);
        RuleFor(x => x.AcceptPrivacyPolicy).Equal(true).WithErrorCode(ValidationCodes.MustAccept);
    }

    private static bool IsPlausibleBirthDate(DateOnly? date, TimeProvider timeProvider)
    {
        if (date is not { } value)
        {
            return false;
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return value <= today && value >= today.AddYears(-120);
    }
}
