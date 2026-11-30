using CityReport.Domain.Constants;
using CityReport.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CityReport.Infrastructure.Identity;

public sealed class UserAccessReader(AppDbContext db)
{
    public async Task<IReadOnlyDictionary<Guid, UserAccess>> ReadAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        var ids = userIds.ToArray();

        var roleRows = await (
            from userRole in db.UserRoles
            where ids.Contains(userRole.UserId)
            join role in db.Roles on userRole.RoleId equals role.Id
            select new { userRole.UserId, userRole.RoleId, RoleName = role.Name })
            .ToListAsync(cancellationToken);

        var roleIds = roleRows.Select(row => row.RoleId).Distinct().ToArray();
        var claims = await db.RoleClaims
            .Where(claim => roleIds.Contains(claim.RoleId) && claim.ClaimType == AppPermissions.ClaimType)
            .Select(claim => new { claim.RoleId, claim.ClaimValue })
            .ToListAsync(cancellationToken);

        var result = new Dictionary<Guid, UserAccess>();
        foreach (var id in ids)
        {
            var rows = roleRows.Where(row => row.UserId == id).ToList();
            var userRoleIds = rows.Select(row => row.RoleId).ToHashSet();
            var roles = rows
                .Select(row => row.RoleName ?? string.Empty)
                .Where(name => name.Length > 0)
                .Order()
                .ToList();
            var permissions = claims
                .Where(claim => userRoleIds.Contains(claim.RoleId) && claim.ClaimValue is not null)
                .Select(claim => claim.ClaimValue!)
                .Distinct()
                .Order()
                .ToList();
            result[id] = new UserAccess(roles, permissions);
        }

        return result;
    }
}
