using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.UnitTests.Support;

public sealed class PingCommandHandler : ICommandHandler<PingCommand, string>
{
    public Task<string> HandleAsync(PingCommand request, CancellationToken cancellationToken) =>
        Task.FromResult($"pong {request.Name}");
}
