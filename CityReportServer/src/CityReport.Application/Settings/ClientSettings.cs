namespace CityReport.Application.Settings;

public sealed class ClientSettings
{
    public const string SectionName = "Client";

    public string BaseUrl { get; set; } = "http://localhost:4200";
}
