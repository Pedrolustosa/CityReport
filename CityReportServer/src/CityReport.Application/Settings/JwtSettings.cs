using System.ComponentModel.DataAnnotations;

namespace CityReport.Application.Settings;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Secret is required. Run: dotnet user-secrets set \"Jwt:Secret\" \"<value with at least 32 characters>\" or set the environment variable Jwt__Secret.")]
    [MinLength(32, ErrorMessage = "Jwt:Secret must have at least 32 characters.")]
    public string Secret { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int ExpirationMinutes { get; set; } = 60;
}
