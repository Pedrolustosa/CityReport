namespace CityReport.Application.Common.Exceptions;

public sealed class DomainException(string code) : AppException(code, 422);
