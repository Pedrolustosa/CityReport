using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Auth.Dtos;

public sealed class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.PostalCode).RequiredText(20);
        RuleFor(x => x.Street).RequiredText(200);
        RuleFor(x => x.Number).RequiredText(20);
        RuleFor(x => x.Complement).OptionalText(100);
        RuleFor(x => x.Neighborhood).RequiredText(100);
        RuleFor(x => x.City).RequiredText(100);
        RuleFor(x => x.State).RequiredText(100);
        RuleFor(x => x.Country).RequiredText(2)
            .Length(2).WithErrorCode(ValidationCodes.InvalidFormat)
            .Matches("^[A-Za-z]{2}$").WithErrorCode(ValidationCodes.InvalidFormat);
        RuleFor(x => x.IbgeStateCode).OptionalText(10);
        RuleFor(x => x.IbgeMunicipalityCode).OptionalText(10);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).WithErrorCode(ValidationCodes.OutOfRange).When(x => x.Latitude.HasValue);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithErrorCode(ValidationCodes.OutOfRange).When(x => x.Longitude.HasValue);
    }
}
