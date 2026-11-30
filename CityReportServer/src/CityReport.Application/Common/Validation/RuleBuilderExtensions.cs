using System.Text.RegularExpressions;
using FluentValidation;

namespace CityReport.Application.Common.Validation;

public static partial class RuleBuilderExtensions
{
    public static IRuleBuilderOptions<T, string> RequiredText<T>(this IRuleBuilder<T, string> rule, int maxLength) =>
        rule.NotEmpty().WithErrorCode(ValidationCodes.Required)
            .MaximumLength(maxLength).WithErrorCode(ValidationCodes.TooLong);

    public static IRuleBuilderOptions<T, string?> OptionalText<T>(this IRuleBuilder<T, string?> rule, int maxLength) =>
        rule.MaximumLength(maxLength).WithErrorCode(ValidationCodes.TooLong);

    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithErrorCode(ValidationCodes.Required)
            .EmailAddress().WithErrorCode(ValidationCodes.InvalidEmail)
            .MaximumLength(256).WithErrorCode(ValidationCodes.TooLong);

    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithErrorCode(ValidationCodes.Required)
            .MinimumLength(8).WithErrorCode(ValidationCodes.PasswordTooShort)
            .MaximumLength(128).WithErrorCode(ValidationCodes.TooLong)
            .Matches("[A-Z]").WithErrorCode(ValidationCodes.PasswordRequiresUpper)
            .Matches("[a-z]").WithErrorCode(ValidationCodes.PasswordRequiresLower)
            .Matches("[0-9]").WithErrorCode(ValidationCodes.PasswordRequiresDigit)
            .Matches("[^a-zA-Z0-9]").WithErrorCode(ValidationCodes.PasswordRequiresSymbol);

    public static IRuleBuilderOptions<T, string?> ValidPhone<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(phone => string.IsNullOrEmpty(phone) || PhoneRegex().IsMatch(phone))
            .WithErrorCode(ValidationCodes.InvalidFormat);

    public static IRuleBuilderOptions<T, string?> ValidHttpUrl<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(2048).WithErrorCode(ValidationCodes.TooLong)
            .Must(url => string.IsNullOrEmpty(url) || IsHttpUrl(url))
            .WithErrorCode(ValidationCodes.InvalidFormat);

    private static bool IsHttpUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    [GeneratedRegex(@"^\+[1-9]\d{6,14}$")]
    private static partial Regex PhoneRegex();
}
