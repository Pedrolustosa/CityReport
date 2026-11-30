namespace CityReport.Application.Common.Validation;

public static class ValidationCodes
{
    public const string Required = "required";
    public const string InvalidEmail = "invalid_email";
    public const string InvalidFormat = "invalid_format";
    public const string TooLong = "too_long";
    public const string TooShort = "too_short";
    public const string OutOfRange = "out_of_range";
    public const string PasswordTooShort = "password_too_short";
    public const string PasswordRequiresUpper = "password_requires_upper";
    public const string PasswordRequiresLower = "password_requires_lower";
    public const string PasswordRequiresDigit = "password_requires_digit";
    public const string PasswordRequiresSymbol = "password_requires_symbol";
    public const string MustAccept = "must_accept";
    public const string UnknownPermission = "unknown_permission";
}
