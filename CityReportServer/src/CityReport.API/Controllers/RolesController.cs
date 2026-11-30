using CityReport.API.Contracts.Requests.Roles;
using CityReport.API.Contracts.Responses.Roles;
using CityReport.API.Mapping;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Roles.ListRoles;
using CityReport.Application.Roles.UpdateRolePermissions;
using CityReport.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CityReport.API.Controllers;

[ApiController]
[Route("api/roles")]
public sealed class RolesController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.Roles.View)]
    public async Task<ActionResult<RolesResponse>> List(CancellationToken cancellationToken)
    {
        var overview = await dispatcher.QueryAsync(new ListRolesQuery(), cancellationToken);
        return Ok(overview.ToResponse());
    }

    [HttpPut("{name}/permissions")]
    [Authorize(Policy = AppPermissions.Roles.Update)]
    public async Task<ActionResult<RoleResponse>> UpdatePermissions(string name, UpdateRolePermissionsRequest request, CancellationToken cancellationToken)
    {
        var role = await dispatcher.SendAsync(new UpdateRolePermissionsCommand(name, request.Permissions), cancellationToken);
        return Ok(role.ToResponse());
    }
}
