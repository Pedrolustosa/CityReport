using System.Collections.Concurrent;
using CityReport.Application.Interfaces.Email;

namespace CityReport.IntegrationTests.Support;

public sealed class CapturingEmailSender : IEmailSender
{
    private readonly ConcurrentQueue<CapturedEmail> messages = new();

    public IReadOnlyCollection<CapturedEmail> Messages => messages.ToArray();

    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken)
    {
        messages.Enqueue(new CapturedEmail(to, subject, htmlBody));
        return Task.CompletedTask;
    }
}
