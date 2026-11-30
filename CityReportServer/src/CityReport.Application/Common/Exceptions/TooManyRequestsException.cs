namespace CityReport.Application.Common.Exceptions;

public sealed class TooManyRequestsException(int retryAfterSeconds) : AppException("too_many_requests", 429)
{
    public int RetryAfterSeconds { get; } = retryAfterSeconds;
}
