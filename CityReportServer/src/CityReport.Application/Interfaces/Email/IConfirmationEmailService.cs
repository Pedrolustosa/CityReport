using CityReport.Application.Auth.Dtos;

namespace CityReport.Application.Interfaces.Email;

public interface IConfirmationEmailService
{
    Task SendAsync(PendingConfirmationDto user, string templateName, bool enforceMinimumInterval, CancellationToken cancellationToken);
}
