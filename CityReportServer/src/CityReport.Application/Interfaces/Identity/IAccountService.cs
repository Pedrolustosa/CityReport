using CityReport.Application.Auth.Dtos;

namespace CityReport.Application.Interfaces.Identity;

public interface IAccountService
{
    Task<PendingConfirmationDto> CreateUserAsync(CreateUserDto user, string password, string role, CancellationToken cancellationToken);

    Task<string> GenerateConfirmationTokenAsync(Guid userId, CancellationToken cancellationToken);

    Task ConfirmEmailAsync(Guid userId, string token, CancellationToken cancellationToken);

    Task<Guid> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken);

    Task<PendingConfirmationDto?> FindPendingConfirmationAsync(string email, CancellationToken cancellationToken);
}
