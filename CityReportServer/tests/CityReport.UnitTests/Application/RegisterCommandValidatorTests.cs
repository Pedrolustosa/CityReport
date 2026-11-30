using CityReport.Application.Auth.Register;
using CityReport.Application.Common.Validation;
using CityReport.UnitTests.Support;

namespace CityReport.UnitTests.Application;

public class RegisterCommandValidatorTests
{
    private static readonly FakeTimeProvider Clock = new(new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero));
    private static readonly RegisterCommandValidator Validator = new(Clock);

    private static RegisterCommand Valid() => new(
        "person@example.com",
        "Str0ng!Pass",
        "Person Example",
        new DateOnly(1990, 5, 20),
        "+5581999990000",
        true,
        true);

    [Fact]
    public void Validate_ValidCommand_IsValid()
    {
        Assert.True(Validator.Validate(Valid()).IsValid);
    }

    [Theory]
    [InlineData("short1!", ValidationCodes.PasswordTooShort)]
    [InlineData("alllowercase1!", ValidationCodes.PasswordRequiresUpper)]
    [InlineData("ALLUPPERCASE1!", ValidationCodes.PasswordRequiresLower)]
    [InlineData("NoDigitsHere!", ValidationCodes.PasswordRequiresDigit)]
    [InlineData("NoSymbols123", ValidationCodes.PasswordRequiresSymbol)]
    public void Validate_WeakPassword_ReportsSpecificCode(string password, string expectedCode)
    {
        var result = Validator.Validate(Valid() with { Password = password });

        Assert.Contains(result.Errors, error => error.PropertyName == "Password" && error.ErrorCode == expectedCode);
    }

    [Fact]
    public void Validate_FutureBirthDate_IsInvalid()
    {
        var result = Validator.Validate(Valid() with { DateOfBirth = new DateOnly(2027, 1, 1) });

        Assert.Contains(result.Errors, error => error.PropertyName == "DateOfBirth");
    }

    [Fact]
    public void Validate_TermsNotAccepted_IsInvalid()
    {
        var result = Validator.Validate(Valid() with { AcceptTerms = false });

        Assert.Contains(result.Errors, error => error.ErrorCode == ValidationCodes.MustAccept);
    }

    [Fact]
    public void Validate_InvalidPhone_IsInvalid()
    {
        var result = Validator.Validate(Valid() with { PhoneNumber = "81999990000" });

        Assert.Contains(result.Errors, error => error.PropertyName == "PhoneNumber");
    }

    [Fact]
    public void Validate_MissingPhone_IsValid()
    {
        Assert.True(Validator.Validate(Valid() with { PhoneNumber = null }).IsValid);
    }
}
