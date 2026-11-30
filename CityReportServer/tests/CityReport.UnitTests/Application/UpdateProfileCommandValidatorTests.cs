using CityReport.Application.Auth.Dtos;
using CityReport.Application.Auth.UpdateProfile;
using CityReport.UnitTests.Support;

namespace CityReport.UnitTests.Application;

public class UpdateProfileCommandValidatorTests
{
    private static readonly UpdateProfileCommandValidator Validator =
        new(new FakeTimeProvider(new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero)));

    private static AddressDto ValidAddress() => new(
        "01001000", "Praça da Sé", "100", null, "Sé", "São Paulo", "SP", "BR", null, null, null, null);

    [Fact]
    public void Validate_WithoutAddress_IsValid()
    {
        var command = new UpdateProfileCommand("Person", null, null, null, null);

        Assert.True(Validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_CompleteAddress_IsValid()
    {
        var command = new UpdateProfileCommand("Person", null, null, null, ValidAddress());

        Assert.True(Validator.Validate(command).IsValid);
    }

    [Fact]
    public void Validate_AddressMissingStreet_ReportsNestedProperty()
    {
        var command = new UpdateProfileCommand("Person", null, null, null, ValidAddress() with { Street = string.Empty });

        var result = Validator.Validate(command);

        Assert.Contains(result.Errors, error => error.PropertyName == "Address.Street");
    }

    [Fact]
    public void Validate_NonHttpProfilePicture_IsInvalid()
    {
        var command = new UpdateProfileCommand("Person", null, null, "ftp://files.example.com/a.png", null);

        Assert.Contains(Validator.Validate(command).Errors, error => error.PropertyName == "ProfilePictureUrl");
    }
}
