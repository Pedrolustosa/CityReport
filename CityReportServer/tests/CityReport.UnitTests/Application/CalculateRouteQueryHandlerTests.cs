using CityReport.Application.Common.Exceptions;
using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Location.CalculateRoute;
using CityReport.Application.Location.Dtos;
using NSubstitute;

namespace CityReport.UnitTests.Application;

public class CalculateRouteQueryHandlerTests
{
    private static readonly CoordinateDto Origin = new(-8.05, -34.88);
    private static readonly CoordinateDto Destination = new(-8.06, -34.87);

    [Fact]
    public async Task HandleAsync_PublicTransit_ThrowsUnsupported()
    {
        var handler = new CalculateRouteQueryHandler(Substitute.For<IRoutingService>());

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => handler.HandleAsync(new CalculateRouteQuery(Origin, Destination, TransportMode.PublicTransit), CancellationToken.None));

        Assert.Equal("transport_mode_unsupported", exception.Code);
    }

    [Fact]
    public async Task HandleAsync_Car_DelegatesToRoutingService()
    {
        var routing = Substitute.For<IRoutingService>();
        var route = new RouteDto(1000, 100, [Origin, Destination], TransportMode.Car);
        routing.CalculateAsync(Origin, Destination, TransportMode.Car, Arg.Any<CancellationToken>()).Returns(route);
        var handler = new CalculateRouteQueryHandler(routing);

        var result = await handler.HandleAsync(new CalculateRouteQuery(Origin, Destination, TransportMode.Car), CancellationToken.None);

        Assert.Same(route, result);
    }
}
