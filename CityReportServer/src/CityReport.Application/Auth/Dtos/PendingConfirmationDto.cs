namespace CityReport.Application.Auth.Dtos;

public sealed record PendingConfirmationDto(Guid UserId, string Email, string DisplayName);
