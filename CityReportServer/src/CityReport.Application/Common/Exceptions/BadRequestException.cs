namespace CityReport.Application.Common.Exceptions;

public sealed class BadRequestException(string code) : AppException(code, 400);
