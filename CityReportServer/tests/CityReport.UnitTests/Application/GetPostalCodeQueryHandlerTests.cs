using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;
using CityReport.Application.Location.GetPostalCode;
using NSubstitute;

namespace CityReport.UnitTests.Application;

public class GetPostalCodeQueryHandlerTests
{
    private static readonly AddressLookupDto Address =
        new("01001000", "Praça da Sé", "Sé", "São Paulo", "SP", "BR", null, null);

    [Fact]
    public async Task HandleAsync_ShortPostalCode_ThrowsInvalidPostalCode()
    {
        var handler = new GetPostalCodeQueryHandler(Substitute.For<IPostalCodeLookup>());

        var exception = await Assert.ThrowsAsync<BadRequestException>(
            () => handler.HandleAsync(new GetPostalCodeQuery("123"), CancellationToken.None));

        Assert.Equal("invalid_postal_code", exception.Code);
    }

    [Fact]
    public async Task HandleAsync_UnknownPostalCode_ThrowsNotFound()
    {
        var lookup = Substitute.For<IPostalCodeLookup>();
        lookup.LookupAsync("99999999", Arg.Any<CancellationToken>()).Returns((AddressLookupDto?)null);
        var handler = new GetPostalCodeQueryHandler(lookup);

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.HandleAsync(new GetPostalCodeQuery("99999-999"), CancellationToken.None));

        Assert.Equal("postal_code_not_found", exception.Code);
    }

    [Fact]
    public async Task HandleAsync_FormattedPostalCode_NormalizesDigitsAndReturnsAddress()
    {
        var lookup = Substitute.For<IPostalCodeLookup>();
        lookup.LookupAsync("01001000", Arg.Any<CancellationToken>()).Returns(Address);
        var handler = new GetPostalCodeQueryHandler(lookup);

        var result = await handler.HandleAsync(new GetPostalCodeQuery("01001-000"), CancellationToken.None);

        Assert.Equal("São Paulo", result.City);
    }
}
