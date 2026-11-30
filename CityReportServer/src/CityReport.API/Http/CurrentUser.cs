using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;

namespace CityReport.API.Http;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid GetUserId()
    {
        var subject = accessor.HttpContext?.User.FindFirst("sub")?.Value;
        return Guid.TryParse(subject, out var userId)
            ? userId
            : throw new UnauthorizedException("unauthorized");
    }
}
