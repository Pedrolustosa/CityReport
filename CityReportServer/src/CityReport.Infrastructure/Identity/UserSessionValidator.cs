using CityReport.Application.Interfaces.Identity;
using CityReport.Domain.Enums;
using CityReport.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CityReport.Infrastructure.Identity;

public sealed class UserSessionValidator(AppDbContext db) : IUserSessionValidator
{
    public Task<bool> IsValidAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(user => user.Id == userId && user.Status == UserStatus.Active, cancellationToken);
}
