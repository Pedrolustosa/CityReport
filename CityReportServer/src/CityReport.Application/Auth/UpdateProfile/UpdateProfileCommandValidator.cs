using CityReport.Application.Auth.Dtos;
using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Auth.UpdateProfile;

public sealed class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator(TimeProvider timeProvider)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DisplayName).RequiredText(100)
            .MinimumLength(2).WithErrorCode(ValidationCodes.TooShort);
        RuleFor(x => x.DateOfBirth)
            .Must(date => IsPlausibleBirthDate(date, timeProvider)).WithErrorCode(ValidationCodes.OutOfRange);
        RuleFor(x => x.PhoneNumber).ValidPhone();
        RuleFor(x => x.ProfilePictureUrl).ValidHttpUrl();
        RuleFor(x => x.Address!).SetValidator(new AddressDtoValidator()).When(x => x.Address is not null);
    }

    private static bool IsPlausibleBirthDate(DateOnly? date, TimeProvider timeProvider)
    {
        if (date is not { } value)
        {
            return true;
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return value <= today && value >= today.AddYears(-120);
    }
}
