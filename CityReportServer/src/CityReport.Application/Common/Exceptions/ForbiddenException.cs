namespace CityReport.Application.Common.Exceptions;

public sealed class ForbiddenException(string code) : AppException(code, 403);
