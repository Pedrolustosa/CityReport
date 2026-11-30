namespace CityReport.Application.Roles.Dtos;

public sealed record RolesOverviewDto(IReadOnlyList<RoleDto> Roles, IReadOnlyList<string> AvailablePermissions);
