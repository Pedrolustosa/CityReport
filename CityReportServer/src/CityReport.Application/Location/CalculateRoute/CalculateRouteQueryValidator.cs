using CityReport.Application.Common.Validation;
using CityReport.Application.Location.Dtos;
using FluentValidation;

namespace CityReport.Application.Location.CalculateRoute;

public sealed class CalculateRouteQueryValidator : AbstractValidator<CalculateRouteQuery>
{
    public CalculateRouteQueryValidator()
    {
        RuleFor(x => x.Origin).NotNull().WithErrorCode(ValidationCodes.Required)
            .SetValidator(new CoordinateDtoValidator());
        RuleFor(x => x.Destination).NotNull().WithErrorCode(ValidationCodes.Required)
            .SetValidator(new CoordinateDtoValidator());
        RuleFor(x => x.Mode).IsInEnum().WithErrorCode(ValidationCodes.InvalidFormat);
    }
}
