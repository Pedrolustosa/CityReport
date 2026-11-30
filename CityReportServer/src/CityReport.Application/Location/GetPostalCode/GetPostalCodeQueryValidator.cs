using CityReport.Application.Common.Validation;
using FluentValidation;

namespace CityReport.Application.Location.GetPostalCode;

public sealed class GetPostalCodeQueryValidator : AbstractValidator<GetPostalCodeQuery>
{
    public GetPostalCodeQueryValidator()
    {
        RuleFor(x => x.PostalCode).RequiredText(20);
    }
}
