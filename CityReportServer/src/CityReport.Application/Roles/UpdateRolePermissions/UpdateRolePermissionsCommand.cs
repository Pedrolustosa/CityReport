using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Roles.Dtos;

namespace CityReport.Application.Roles.UpdateRolePermissions;

public sealed record UpdateRolePermissionsCommand(string RoleName, IReadOnlyList<string> Permissions) : ICommand<RoleDto>;
