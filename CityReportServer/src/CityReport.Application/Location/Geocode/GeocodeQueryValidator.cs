using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Location.Geocode;

public sealed class GeocodeQueryValidator : AbstractValidator<GeocodeQuery>
{
    public GeocodeQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Query).RequiredText(200)
            .MinimumLength(2).WithErrorCode(ValidationCodes.TooShort);
        RuleFor(x => x.Limit).InclusiveBetween(1, 10).WithErrorCode(ValidationCodes.OutOfRange).When(x => x.Limit.HasValue);
    }
}
