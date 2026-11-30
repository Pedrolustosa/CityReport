using CityReport.Application.Common.Cqrs;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.UnitTests.Support;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CityReport.UnitTests.Application;

public class DispatcherTests
{
    private static IDispatcher CreateDispatcher()
    {
        var services = new ServiceCollection();
        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddScoped<IValidator<PingCommand>, PingCommandValidator>();
        services.AddScoped<IRequestHandler<PingCommand, string>, PingCommandHandler>();
        return services.BuildServiceProvider().CreateScope().ServiceProvider.GetRequiredService<IDispatcher>();
    }

    [Fact]
    public async Task SendAsync_ValidCommand_ReturnsHandlerResult()
    {
        var result = await CreateDispatcher().SendAsync(new PingCommand("city"));

        Assert.Equal("pong city", result);
    }

    [Fact]
    public async Task SendAsync_InvalidCommand_ThrowsValidationExceptionWithCamelCaseKeys()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => CreateDispatcher().SendAsync(new PingCommand(string.Empty)));

        Assert.Equal(400, exception.StatusCode);
        Assert.Equal("validation_failed", exception.Code);
        Assert.Equal(new[] { "required" }, exception.Errors["name"]);
    }
}
