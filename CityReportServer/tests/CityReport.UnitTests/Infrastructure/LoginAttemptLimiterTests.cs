using CityReport.Application.Common.Exceptions;
using CityReport.Application.Settings;
using CityReport.Infrastructure.Identity;
using CityReport.UnitTests.Support;
using Microsoft.Extensions.Options;

namespace CityReport.UnitTests.Infrastructure;

public class LoginAttemptLimiterTests
{
    private static (LoginAttemptLimiter Limiter, FakeTimeProvider Clock) Create()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var settings = Options.Create(new RateLimitingSettings { LoginPermitLimit = 3, LoginWindowMinutes = 5, LoginIpPermitLimit = 10 });
        return (new LoginAttemptLimiter(settings, clock), clock);
    }

    [Fact]
    public void Acquire_FourthAttemptWithinWindow_ThrowsTooManyRequests()
    {
        var (limiter, _) = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@example.com");
        }

        var exception = Assert.Throws<TooManyRequestsException>(() => limiter.Acquire("1.1.1.1", "a@example.com"));

        Assert.True(exception.RetryAfterSeconds > 0);
        Assert.Equal(429, exception.StatusCode);
    }

    [Fact]
    public void Acquire_AfterWindowElapsed_AllowsAgain()
    {
        var (limiter, clock) = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@example.com");
        }

        clock.Advance(TimeSpan.FromMinutes(6));

        limiter.Acquire("1.1.1.1", "a@example.com");
    }

    [Fact]
    public void Reset_AfterSuccessfulLogin_ClearsEmailCounter()
    {
        var (limiter, _) = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@example.com");
        }

        limiter.Reset("1.1.1.1", "a@example.com");

        limiter.Acquire("1.1.1.1", "a@example.com");
    }

    [Fact]
    public void Acquire_DifferentEmails_AreCountedSeparately()
    {
        var (limiter, _) = Create();
        for (var i = 0; i < 3; i++)
        {
            limiter.Acquire("1.1.1.1", "a@example.com");
        }

        limiter.Acquire("1.1.1.1", "b@example.com");
    }
}
