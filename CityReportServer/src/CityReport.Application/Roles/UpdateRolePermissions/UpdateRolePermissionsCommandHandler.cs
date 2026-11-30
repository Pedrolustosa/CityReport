using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Roles.Dtos;
using CityReport.Domain.Constants;

namespace CityReport.Application.Roles.UpdateRolePermissions;

public sealed class UpdateRolePermissionsCommandHandler(IRoleService roles) : ICommandHandler<UpdateRolePermissionsCommand, RoleDto>
{
    public Task<RoleDto> HandleAsync(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.RoleName, AppRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("role_locked");
        }

        return roles.UpdatePermissionsAsync(request.RoleName, request.Permissions.Distinct().ToList(), cancellationToken);
    }
}
