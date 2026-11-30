using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Location.ReverseGeocode;

public sealed class ReverseGeocodeQueryValidator : AbstractValidator<ReverseGeocodeQuery>
{
    public ReverseGeocodeQueryValidator()
    {
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).WithErrorCode(ValidationCodes.OutOfRange);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithErrorCode(ValidationCodes.OutOfRange);
    }
}
