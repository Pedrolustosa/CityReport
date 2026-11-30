using CityReport.Application.Settings;
using CityReport.Domain.Constants;
using CityReport.Infrastructure.Identity;
using CityReport.Infrastructure.Persistence;
using CityReport.Infrastructure.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CityReport.UnitTests.Infrastructure;

public class IdentitySeederTests
{
    private static ServiceProvider CreateProvider(string adminPassword, string userPassword)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(TimeProvider.System);
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();
        services.AddSingleton(Options.Create(new SeedSettings
        {
            Admin = new SeedUserSettings { Email = "admin@test.local", DisplayName = "Admin", DateOfBirth = "1990-01-01", Password = adminPassword },
            User = new SeedUserSettings { Email = "user@test.local", DisplayName = "User", DateOfBirth = "1995-01-01", Password = userPassword }
        }));
        services.AddScoped<IdentitySeeder>();
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task SeedAsync_EmptyDatabase_CreatesRolesAndConfirmedUsers()
    {
        using var provider = CreateProvider("Adm1n!Test#2026", "Us3r!Test#2026");
        using var scope = provider.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync(CancellationToken.None);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await users.FindByEmailAsync("admin@test.local");
        Assert.NotNull(admin);
        Assert.True(admin.EmailConfirmed);
        Assert.True(await users.IsInRoleAsync(admin, AppRoles.Admin));
    }

    [Fact]
    public async Task SeedAsync_RunTwice_DoesNotDuplicateUsersOrRoles()
    {
        using var provider = CreateProvider("Adm1n!Test#2026", "Us3r!Test#2026");
        using var scope = provider.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();

        await seeder.SeedAsync(CancellationToken.None);
        await seeder.SeedAsync(CancellationToken.None);

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(2, await db.Users.CountAsync());
        Assert.Equal(2, await db.Roles.CountAsync());
    }

    [Fact]
    public async Task SeedAsync_EmptyPassword_SkipsUser()
    {
        using var provider = CreateProvider(string.Empty, "Us3r!Test#2026");
        using var scope = provider.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync(CancellationToken.None);

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        Assert.Null(await users.FindByEmailAsync("admin@test.local"));
        Assert.NotNull(await users.FindByEmailAsync("user@test.local"));
    }

    [Fact]
    public async Task SeedAsync_UserRole_ReceivesDefaultPermissionsOnly()
    {
        using var provider = CreateProvider("Adm1n!Test#2026", "Us3r!Test#2026");
        using var scope = provider.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync(CancellationToken.None);

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var role = await roles.FindByNameAsync(AppRoles.User);
        var claims = await roles.GetClaimsAsync(role!);
        Assert.Equal(AppPermissions.UserDefaults.Count, claims.Count);
        Assert.DoesNotContain(claims, claim => claim.Value == AppPermissions.Users.View);
    }
}
