using CityReport.Application.Auth.Dtos;
using CityReport.Application.Users.Dtos;
using CityReport.Domain.Enums;

namespace CityReport.Application.Interfaces.Identity;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken cancellationToken);

    Task<UserDto> UpdateProfileAsync(Guid userId, UpdateProfileDto profile, CancellationToken cancellationToken);

    Task<UserDto> SetStatusAsync(Guid userId, UserStatus status, CancellationToken cancellationToken);

    Task<UserStatsDto> GetStatsAsync(DateTime nowUtc, int months, CancellationToken cancellationToken);
}
