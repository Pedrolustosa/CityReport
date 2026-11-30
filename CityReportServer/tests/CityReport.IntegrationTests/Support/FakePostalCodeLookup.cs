using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.IntegrationTests.Support;

public sealed class FakePostalCodeLookup : IPostalCodeLookup
{
    public Task<AddressLookupDto?> LookupAsync(string postalCode, CancellationToken cancellationToken) =>
        Task.FromResult<AddressLookupDto?>(postalCode == "01001000"
            ? new AddressLookupDto("01001000", "Praça da Sé", "Sé", "São Paulo", "SP", "BR", null, null)
            : null);
}
