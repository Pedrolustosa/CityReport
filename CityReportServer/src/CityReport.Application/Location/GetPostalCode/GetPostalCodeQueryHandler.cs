using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.GetPostalCode;

public sealed class GetPostalCodeQueryHandler(IPostalCodeLookup lookup) : IQueryHandler<GetPostalCodeQuery, AddressLookupDto>
{
    public async Task<AddressLookupDto> HandleAsync(GetPostalCodeQuery request, CancellationToken cancellationToken)
    {
        var digits = new string(request.PostalCode.Where(char.IsDigit).ToArray());
        if (digits.Length != 8)
        {
            throw new BadRequestException("invalid_postal_code");
        }

        return await lookup.LookupAsync(digits, cancellationToken)
            ?? throw new NotFoundException("postal_code_not_found");
    }
}
