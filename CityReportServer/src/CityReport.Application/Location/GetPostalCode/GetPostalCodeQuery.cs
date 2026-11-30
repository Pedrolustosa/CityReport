using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.GetPostalCode;

public sealed record GetPostalCodeQuery(string PostalCode) : IQuery<AddressLookupDto>;
