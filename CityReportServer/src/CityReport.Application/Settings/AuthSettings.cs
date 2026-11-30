namespace CityReport.Application.Settings;

public sealed class AuthSettings
{
    public const string SectionName = "Auth";

    public int EmailConfirmationTokenLifespanHours { get; set; } = 24;
    public int ResendMinimumIntervalSeconds { get; set; } = 60;
}
