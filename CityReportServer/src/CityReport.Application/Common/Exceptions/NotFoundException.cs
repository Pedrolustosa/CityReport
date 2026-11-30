namespace CityReport.Application.Common.Exceptions;

public sealed class NotFoundException(string code) : AppException(code, 404);
