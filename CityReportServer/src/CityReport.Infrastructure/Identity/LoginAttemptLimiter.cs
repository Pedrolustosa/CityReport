using System.Collections.Concurrent;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Settings;
using Microsoft.Extensions.Options;

namespace CityReport.Infrastructure.Identity;

public sealed class LoginAttemptLimiter(IOptions<RateLimitingSettings> options, TimeProvider timeProvider) : ILoginAttemptLimiter
{
    private readonly ConcurrentDictionary<string, List<DateTimeOffset>> attempts = new();

    public void Acquire(string ipAddress, string email)
    {
        var settings = options.Value;
        var window = TimeSpan.FromMinutes(settings.LoginWindowMinutes);
        var now = timeProvider.GetUtcNow();

        Check($"login:{ipAddress}:{email}", settings.LoginPermitLimit, window, now);
        Check($"login-ip:{ipAddress}", settings.LoginIpPermitLimit, window, now);
    }

    public void Reset(string ipAddress, string email) =>
        attempts.TryRemove($"login:{ipAddress}:{email}", out _);

    private void Check(string key, int limit, TimeSpan window, DateTimeOffset now)
    {
        var list = attempts.GetOrAdd(key, _ => []);
        lock (list)
        {
            list.RemoveAll(timestamp => now - timestamp >= window);
            if (list.Count >= limit)
            {
                var retryAfter = (int)Math.Ceiling((list[0] + window - now).TotalSeconds);
                throw new TooManyRequestsException(Math.Max(retryAfter, 1));
            }

            list.Add(now);
        }
    }
}
