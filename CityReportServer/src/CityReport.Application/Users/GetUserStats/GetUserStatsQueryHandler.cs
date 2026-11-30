using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Users.Dtos;

namespace CityReport.Application.Users.GetUserStats;

public sealed class GetUserStatsQueryHandler(IUserService users, TimeProvider timeProvider) : IQueryHandler<GetUserStatsQuery, UserStatsDto>
{
    public Task<UserStatsDto> HandleAsync(GetUserStatsQuery request, CancellationToken cancellationToken) =>
        users.GetStatsAsync(timeProvider.GetUtcNow().UtcDateTime, 6, cancellationToken);
}
