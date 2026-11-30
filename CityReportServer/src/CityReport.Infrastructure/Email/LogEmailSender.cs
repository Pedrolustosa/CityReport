using System.Net;
using System.Text.RegularExpressions;
using CityReport.Application.Interfaces.Email;
using Microsoft.Extensions.Logging;

namespace CityReport.Infrastructure.Email;

public sealed partial class LogEmailSender(ILogger<LogEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken)
    {
        var link = LinkRegex().Match(htmlBody);
        var href = link.Success ? WebUtility.HtmlDecode(link.Groups[1].Value) : string.Empty;
        logger.LogInformation("Email to {To} | Subject: {Subject} | Link: {Link}", to, subject, href);
        return Task.CompletedTask;
    }

    [GeneratedRegex("href=\"([^\"]+)\"")]
    private static partial Regex LinkRegex();
}
