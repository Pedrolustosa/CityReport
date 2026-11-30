namespace CityReport.Application.Common.Exceptions;

public sealed class RequestValidationException(IReadOnlyDictionary<string, string[]> errors) : AppException("validation_failed", 400)
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
