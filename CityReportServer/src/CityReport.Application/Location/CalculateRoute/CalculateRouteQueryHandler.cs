using CityReport.Application.Common.Exceptions;
using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.CalculateRoute;

public sealed class CalculateRouteQueryHandler(IRoutingService routing) : IQueryHandler<CalculateRouteQuery, RouteDto>
{
    public Task<RouteDto> HandleAsync(CalculateRouteQuery request, CancellationToken cancellationToken)
    {
        if (request.Mode == TransportMode.PublicTransit)
        {
            throw new DomainException("transport_mode_unsupported");
        }

        return routing.CalculateAsync(request.Origin, request.Destination, request.Mode, cancellationToken);
    }
}
