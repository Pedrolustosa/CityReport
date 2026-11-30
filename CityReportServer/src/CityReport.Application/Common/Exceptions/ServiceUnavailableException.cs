namespace CityReport.Application.Common.Exceptions;

public sealed class ServiceUnavailableException(string code) : AppException(code, 503);
