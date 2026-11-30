using CityReport.API.Contracts.Responses.Roles;
using CityReport.Application.Roles.Dtos;

namespace CityReport.API.Mapping;

public static class RolesMappings
{
    public static RoleResponse ToResponse(this RoleDto dto) =>
        new(dto.Name, dto.Permissions, dto.IsLocked);

    public static RolesResponse ToResponse(this RolesOverviewDto dto) =>
        new(dto.Roles.Select(role => role.ToResponse()).ToList(), dto.AvailablePermissions);
}
