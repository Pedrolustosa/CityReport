using CityReport.Application.Interfaces.Cqrs;

namespace CityReport.UnitTests.Support;

public sealed record PingCommand(string Name) : ICommand<string>;
