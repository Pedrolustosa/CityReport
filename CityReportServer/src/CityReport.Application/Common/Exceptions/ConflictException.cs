namespace CityReport.Application.Common.Exceptions;

public sealed class ConflictException(string code) : AppException(code, 409);
