using CityReport.Application.Enums;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Location.Dtos;

namespace CityReport.Application.Location.ListTransportModes;

public sealed class ListTransportModesQueryHandler : IQueryHandler<ListTransportModesQuery, IReadOnlyList<TransportModeDto>>
{
    public Task<IReadOnlyList<TransportModeDto>> HandleAsync(ListTransportModesQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<TransportModeDto> modes =
        [
            new(TransportMode.Car, true),
            new(TransportMode.Motorcycle, true),
            new(TransportMode.PublicTransit, false)
        ];

        return Task.FromResult(modes);
    }
}
