using System.Security.Claims;
using CityReport.Application.Common.Exceptions;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Roles.Dtos;
using CityReport.Domain.Constants;
using CityReport.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CityReport.Infrastructure.Identity;

public sealed class RoleService(RoleManager<IdentityRole<Guid>> roles, AppDbContext db) : IRoleService
{
    public async Task<RolesOverviewDto> ListAsync(CancellationToken cancellationToken)
    {
        var roleList = await db.Roles.AsNoTracking().OrderBy(role => role.Name).ToListAsync(cancellationToken);
        var claims = await db.RoleClaims.AsNoTracking()
            .Where(claim => claim.ClaimType == AppPermissions.ClaimType)
            .ToListAsync(cancellationToken);

        var result = roleList
            .Select(role => new RoleDto(
                role.Name ?? string.Empty,
                claims.Where(claim => claim.RoleId == role.Id && claim.ClaimValue is not null)
                    .Select(claim => claim.ClaimValue!)
                    .Order()
                    .ToList(),
                role.Name == AppRoles.Admin))
            .ToList();

        return new RolesOverviewDto(result, AppPermissions.All);
    }

    public async Task<RoleDto> UpdatePermissionsAsync(string roleName, IReadOnlyList<string> permissions, CancellationToken cancellationToken)
    {
        var role = await roles.FindByNameAsync(roleName) ?? throw new NotFoundException("role_not_found");
        var current = (await roles.GetClaimsAsync(role)).Where(claim => claim.Type == AppPermissions.ClaimType).ToList();

        foreach (var claim in current.Where(claim => !permissions.Contains(claim.Value)))
        {
            await roles.RemoveClaimAsync(role, claim);
        }

        foreach (var permission in permissions.Where(permission => current.All(claim => claim.Value != permission)))
        {
            await roles.AddClaimAsync(role, new Claim(AppPermissions.ClaimType, permission));
        }

        var updated = (await roles.GetClaimsAsync(role))
            .Where(claim => claim.Type == AppPermissions.ClaimType)
            .Select(claim => claim.Value)
            .Order()
            .ToList();

        return new RoleDto(role.Name ?? roleName, updated, role.Name == AppRoles.Admin);
    }
}
