using CityReport.Application.Location.Geocode;

namespace CityReport.UnitTests.Application;

public class GeocodeQueryValidatorTests
{
    private static readonly GeocodeQueryValidator Validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    public void Validate_TooShortQuery_IsInvalid(string query)
    {
        Assert.False(Validator.Validate(new GeocodeQuery(query, null)).IsValid);
    }

    [Fact]
    public void Validate_LimitOutOfRange_IsInvalid()
    {
        Assert.False(Validator.Validate(new GeocodeQuery("Recife", 50)).IsValid);
    }

    [Fact]
    public void Validate_ReasonableQuery_IsValid()
    {
        Assert.True(Validator.Validate(new GeocodeQuery("Recife", 5)).IsValid);
    }
}
