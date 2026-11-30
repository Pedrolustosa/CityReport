using CityReport.Application.Common.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace CityReport.Infrastructure.Identity;

public static class IdentityErrorMapper
{
    public static RequestValidationException ToValidationException(IEnumerable<IdentityError> errors)
    {
        var map = new Dictionary<string, List<string>>();
        foreach (var error in errors)
        {
            var field = FieldFor(error.Code);
            if (!map.TryGetValue(field, out var list))
            {
                list = [];
                map[field] = list;
            }

            list.Add($"identity.{error.Code}");
        }

        return new RequestValidationException(map.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray()));
    }

    private static string FieldFor(string code)
    {
        if (code.StartsWith("Password", StringComparison.Ordinal))
        {
            return "password";
        }

        if (code.Contains("Email", StringComparison.Ordinal) || code.Contains("UserName", StringComparison.Ordinal))
        {
            return "email";
        }

        return "identity";
    }
}
