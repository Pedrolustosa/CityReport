using CityReport.API.Contracts.Requests.Users;
using CityReport.API.Contracts.Responses.Auth;
using CityReport.API.Mapping;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Users.ListUsers;
using CityReport.Application.Users.SetUserStatus;
using CityReport.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CityReport.API.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AppPermissions.Users.View)]
    public async Task<ActionResult<IReadOnlyList<UserResponse>>> List(CancellationToken cancellationToken)
    {
        var users = await dispatcher.QueryAsync(new ListUsersQuery(), cancellationToken);
        return Ok(users.Select(user => user.ToResponse()).ToList());
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Policy = AppPermissions.Users.Update)]
    public async Task<ActionResult<UserResponse>> UpdateStatus(Guid id, UpdateUserStatusRequest request, CancellationToken cancellationToken)
    {
        var user = await dispatcher.SendAsync(new SetUserStatusCommand(id, request.Status), cancellationToken);
        return Ok(user.ToResponse());
    }
}
