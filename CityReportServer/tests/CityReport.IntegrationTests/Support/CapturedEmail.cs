namespace CityReport.IntegrationTests.Support;

public sealed record CapturedEmail(string To, string Subject, string HtmlBody);
