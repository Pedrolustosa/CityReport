using System.Globalization;
using System.Security.Claims;
using CityReport.Application.Settings;
using CityReport.Domain.Constants;
using CityReport.Domain.Enums;
using CityReport.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CityReport.Infrastructure.Seed;

public sealed class IdentitySeeder(
    RoleManager<IdentityRole<Guid>> roles,
    UserManager<ApplicationUser> users,
    IOptions<SeedSettings> options,
    TimeProvider timeProvider,
    ILogger<IdentitySeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await EnsureRoleAsync(AppRoles.Admin, AppPermissions.All);
        await EnsureRoleAsync(AppRoles.User, AppPermissions.UserDefaults);

        var settings = options.Value;
        await EnsureUserAsync(settings.Admin, AppRoles.Admin);
        await EnsureUserAsync(settings.User, AppRoles.User);
    }

    private async Task EnsureRoleAsync(string name, IReadOnlyList<string> permissions)
    {
        if (await roles.RoleExistsAsync(name))
        {
            return;
        }

        var role = new IdentityRole<Guid>(name) { Id = Guid.NewGuid() };
        var created = await roles.CreateAsync(role);
        if (!created.Succeeded)
        {
            logger.LogError("Could not create role {Role}: {Errors}", name, string.Join(", ", created.Errors.Select(error => error.Code)));
            return;
        }

        foreach (var permission in permissions)
        {
            await roles.AddClaimAsync(role, new Claim(AppPermissions.ClaimType, permission));
        }
    }

    private async Task EnsureUserAsync(SeedUserSettings settings, string role)
    {
        if (string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
        {
            logger.LogWarning("Seed user for role {Role} skipped: email or password not configured.", role);
            return;
        }

        var email = settings.Email.Trim().ToLowerInvariant();
        if (await users.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        DateOnly? dateOfBirth = DateOnly.TryParse(settings.DateOfBirth, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = string.IsNullOrWhiteSpace(settings.DisplayName) ? email : settings.DisplayName.Trim(),
            DateOfBirth = dateOfBirth,
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
            TermsAcceptedAt = now,
            PrivacyPolicyAcceptedAt = now
        };

        var created = await users.CreateAsync(user, settings.Password);
        if (!created.Succeeded)
        {
            logger.LogError("Could not create seed user for role {Role}: {Errors}", role, string.Join(", ", created.Errors.Select(error => error.Code)));
            return;
        }

        await users.AddToRoleAsync(user, role);
    }
}
