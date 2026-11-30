using CityReport.API.Contracts.Requests.Auth;
using CityReport.API.Contracts.Responses.Auth;
using CityReport.API.Mapping;
using CityReport.Application.Auth.GetCurrentUser;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Identity;
using CityReport.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CityReport.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IDispatcher dispatcher, ILoginAttemptLimiter loginLimiter) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("register")]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new RegisterResponse(result.Email));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();

        loginLimiter.Acquire(ipAddress, email);
        var result = await dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        loginLimiter.Reset(ipAddress, email);

        return Ok(result.ToResponse());
    }

    [HttpPost("confirm-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return NoContent();
    }

    [HttpPost("resend-confirmation")]
    [AllowAnonymous]
    [EnableRateLimiting("resend")]
    public async Task<IActionResult> ResendConfirmation(ResendConfirmationRequest request, CancellationToken cancellationToken)
    {
        await dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return Accepted();
    }

    [HttpGet("me")]
    [Authorize(Policy = AppPermissions.Profile.View)]
    public async Task<ActionResult<UserResponse>> GetMe(CancellationToken cancellationToken)
    {
        var user = await dispatcher.QueryAsync(new GetCurrentUserQuery(), cancellationToken);
        return Ok(user.ToResponse());
    }

    [HttpPut("me")]
    [Authorize(Policy = AppPermissions.Profile.Update)]
    public async Task<ActionResult<UserResponse>> UpdateMe(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var user = await dispatcher.SendAsync(request.ToCommand(), cancellationToken);
        return Ok(user.ToResponse());
    }
}
