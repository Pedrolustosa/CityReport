using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Interfaces.Location;

public interface IPostalCodeLookup
{
    Task<AddressLookupDto?> LookupAsync(string postalCode, CancellationToken cancellationToken);
}
