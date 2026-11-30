using System.Text.Json;
using CityReport.API.Http;
using CityReport.Application.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace CityReport.UnitTests.Api;

public class GlobalExceptionHandlerTests
{
    private static async Task<(DefaultHttpContext Context, JsonElement Body)> HandleAsync(Exception exception)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddOptions();
        services.AddProblemDetails();
        var provider = services.BuildServiceProvider();

        var context = new DefaultHttpContext { RequestServices = provider };
        context.Response.Body = new MemoryStream();

        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance,
            provider.GetRequiredService<IProblemDetailsService>());

        Assert.True(await handler.TryHandleAsync(context, exception, CancellationToken.None));

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        return (context, document.RootElement.Clone());
    }

    [Fact]
    public async Task TryHandleAsync_ValidationException_Returns400WithErrors()
    {
        var errors = new Dictionary<string, string[]> { ["email"] = ["invalid_email"] };

        var (context, body) = await HandleAsync(new RequestValidationException(errors));

        Assert.Equal(400, context.Response.StatusCode);
        Assert.Equal("validation_failed", body.GetProperty("code").GetString());
        Assert.Equal("invalid_email", body.GetProperty("errors").GetProperty("email")[0].GetString());
    }

    [Fact]
    public async Task TryHandleAsync_TooManyRequests_SetsRetryAfterHeaderAndBody()
    {
        var (context, body) = await HandleAsync(new TooManyRequestsException(42));

        Assert.Equal(429, context.Response.StatusCode);
        Assert.Equal("42", context.Response.Headers.RetryAfter.ToString());
        Assert.Equal(42, body.GetProperty("retryAfterSeconds").GetInt32());
        Assert.Equal("too_many_requests", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_UnexpectedException_Returns500InternalError()
    {
        var (context, body) = await HandleAsync(new InvalidOperationException("boom"));

        Assert.Equal(500, context.Response.StatusCode);
        Assert.Equal("internal_error", body.GetProperty("code").GetString());
    }

    [Theory]
    [InlineData(typeof(UnauthorizedException), 401)]
    [InlineData(typeof(ForbiddenException), 403)]
    [InlineData(typeof(NotFoundException), 404)]
    [InlineData(typeof(ConflictException), 409)]
    [InlineData(typeof(DomainException), 422)]
    [InlineData(typeof(ServiceUnavailableException), 503)]
    public async Task TryHandleAsync_AppException_UsesItsStatusAndCode(Type type, int expectedStatus)
    {
        var exception = (Exception)Activator.CreateInstance(type, "custom_code")!;

        var (context, body) = await HandleAsync(exception);

        Assert.Equal(expectedStatus, context.Response.StatusCode);
        Assert.Equal("custom_code", body.GetProperty("code").GetString());
    }
}
