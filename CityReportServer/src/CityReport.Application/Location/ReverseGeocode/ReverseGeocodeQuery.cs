using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ReverseGeocode;

public sealed record ReverseGeocodeQuery(double Latitude, double Longitude) : IQuery<PlaceDto>;
