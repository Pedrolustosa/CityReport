using CityReport.API.Contracts.Responses.Dashboard;
using CityReport.API.Mapping;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Users.GetUserStats;
using CityReport.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CityReport.API.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(IDispatcher dispatcher) : ControllerBase
{
    [HttpGet("user-stats")]
    [Authorize(Policy = AppPermissions.Users.View)]
    public async Task<ActionResult<UserStatsResponse>> GetUserStats(CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "private, no-store";
        var stats = await dispatcher.QueryAsync(new GetUserStatsQuery(), cancellationToken);
        return Ok(stats.ToResponse());
    }
}
