using CityReport.API.Contracts.Responses.Dashboard;
using CityReport.Application.Users.Dtos;

namespace CityReport.API.Mapping;

public static class DashboardMappings
{
    public static UserStatsResponse ToResponse(this UserStatsDto dto) =>
        new(
            dto.Total,
            dto.Active,
            dto.Inactive,
            dto.Unconfirmed,
            dto.Registrations.Select(item => new MonthlyCountResponse(item.Month, item.Count)).ToList());
}
