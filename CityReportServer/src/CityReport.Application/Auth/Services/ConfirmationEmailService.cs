using CityReport.Application.Auth.Dtos;
using CityReport.Application.Interfaces.Email;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CityReport.Application.Auth.Services;

public sealed class ConfirmationEmailService(
    IAccountService accounts,
    IEmailTemplateRenderer renderer,
    IEmailSender sender,
    IOptions<ClientSettings> client,
    IOptions<AuthSettings> auth,
    IMemoryCache cache) : IConfirmationEmailService
{
    public async Task SendAsync(PendingConfirmationDto user, string templateName, bool enforceMinimumInterval, CancellationToken cancellationToken)
    {
        if (enforceMinimumInterval)
        {
            var key = $"confirmation-email:{user.UserId}";
            if (cache.TryGetValue(key, out _))
            {
                return;
            }

            cache.Set(key, true, TimeSpan.FromSeconds(auth.Value.ResendMinimumIntervalSeconds));
        }

        var token = await accounts.GenerateConfirmationTokenAsync(user.UserId, cancellationToken);
        var link = $"{client.Value.BaseUrl.TrimEnd('/')}/confirm-email?userId={user.UserId}&token={token}";
        var values = new Dictionary<string, string>
        {
            ["displayName"] = user.DisplayName,
            ["link"] = link
        };

        var rendered = renderer.Render(templateName, values);
        await sender.SendAsync(user.Email, rendered.Subject, rendered.HtmlBody, cancellationToken);
    }
}
