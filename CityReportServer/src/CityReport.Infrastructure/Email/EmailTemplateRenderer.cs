using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Email;
using Microsoft.Extensions.Configuration;

namespace CityReport.Infrastructure.Email;

public sealed partial class EmailTemplateRenderer(IConfiguration configuration) : IEmailTemplateRenderer
{
    public RenderedEmailDto Render(string templateName, IReadOnlyDictionary<string, string> values)
    {
        var resourceName = $"{typeof(EmailTemplateRenderer).Namespace}.Templates.{templateName}.html";
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Email template '{templateName}' was not found.");
        using var reader = new StreamReader(stream);
        var html = reader.ReadToEnd();

        var all = new Dictionary<string, string>(values)
        {
            ["appName"] = configuration["Project"] ?? "CityReport"
        };

        foreach (var (key, value) in all)
        {
            html = html.Replace("{{" + key + "}}", WebUtility.HtmlEncode(value));
        }

        var match = TitleRegex().Match(html);
        var subject = match.Success ? WebUtility.HtmlDecode(match.Groups[1].Value.Trim()) : templateName;
        return new RenderedEmailDto(subject, html);
    }

    [GeneratedRegex("<title>(.*?)</title>", RegexOptions.Singleline)]
    private static partial Regex TitleRegex();
}
