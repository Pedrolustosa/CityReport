namespace CityReport.Application.Common.Exceptions;

public sealed class UnauthorizedException(string code) : AppException(code, 401);
