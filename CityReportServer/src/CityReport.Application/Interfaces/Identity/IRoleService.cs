using CityReport.Application.Roles.Dtos;

namespace CityReport.Application.Interfaces.Identity;

public interface IRoleService
{
    Task<RolesOverviewDto> ListAsync(CancellationToken cancellationToken);

    Task<RoleDto> UpdatePermissionsAsync(string roleName, IReadOnlyList<string> permissions, CancellationToken cancellationToken);
}
