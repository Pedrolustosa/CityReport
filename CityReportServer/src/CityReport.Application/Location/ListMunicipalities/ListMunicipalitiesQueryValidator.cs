using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Location.ListMunicipalities;

public sealed class ListMunicipalitiesQueryValidator : AbstractValidator<ListMunicipalitiesQuery>
{
    public ListMunicipalitiesQueryValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.StateAcronym).NotEmpty().WithErrorCode(ValidationCodes.Required)
            .Matches("^[A-Za-z]{2}$").WithErrorCode(ValidationCodes.InvalidFormat);
    }
}
