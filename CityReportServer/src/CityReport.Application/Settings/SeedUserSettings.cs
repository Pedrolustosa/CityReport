namespace CityReport.Application.Settings;

public sealed class SeedUserSettings
{
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? DateOfBirth { get; set; }
    public string Password { get; set; } = string.Empty;
}
