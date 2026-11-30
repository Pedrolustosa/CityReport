using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Users.Dtos;

namespace CityReport.Application.Users.GetUserStats;

public sealed record GetUserStatsQuery : IQuery<UserStatsDto>;
