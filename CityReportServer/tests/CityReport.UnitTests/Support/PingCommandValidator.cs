using FluentValidation;

namespace CityReport.UnitTests.Support;

public sealed class PingCommandValidator : AbstractValidator<PingCommand>
{
    public PingCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithErrorCode("required");
    }
}
