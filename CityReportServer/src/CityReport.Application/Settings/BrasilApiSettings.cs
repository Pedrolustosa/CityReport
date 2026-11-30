namespace CityReport.Application.Settings;

public sealed class BrasilApiSettings
{
    public const string SectionName = "BrasilApi";

    public string BaseUrl { get; set; } = "https://brasilapi.com.br/";
}
