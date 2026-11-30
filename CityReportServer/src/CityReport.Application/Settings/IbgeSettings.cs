namespace CityReport.Application.Settings;

public sealed class IbgeSettings
{
    public const string SectionName = "Ibge";

    public string BaseUrl { get; set; } = "https://servicodados.ibge.gov.br/";
}
