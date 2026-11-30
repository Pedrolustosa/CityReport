using CityReport.Application.Interfaces.Email;
using CityReport.Application.Interfaces.Location;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CityReport.IntegrationTests.Support;

public sealed class CityReportFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "Adm1n!Test#2026";
    public const string UserEmail = "user@test.local";
    public const string UserPassword = "Us3r!Test#2026";

    private readonly string databasePath = Path.Combine(Path.GetTempPath(), $"cityreport-{Guid.NewGuid():N}.db");

    public CapturingEmailSender Emails { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={databasePath}");
        builder.UseSetting("Jwt:Secret", Convert.ToBase64String(new byte[48].Select((_, i) => (byte)(i + 7)).ToArray()));
        builder.UseSetting("Seed:Admin:Email", AdminEmail);
        builder.UseSetting("Seed:Admin:Password", AdminPassword);
        builder.UseSetting("Seed:User:Email", UserEmail);
        builder.UseSetting("Seed:User:Password", UserPassword);

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<IEmailSender>(Emails);
            services.RemoveAll<IPostalCodeLookup>();
            services.AddSingleton<IPostalCodeLookup, FakePostalCodeLookup>();
            services.RemoveAll<IIbgeLocalityService>();
            services.AddSingleton<IIbgeLocalityService, FakeIbgeLocalityService>();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            foreach (var path in new[] { databasePath, databasePath + "-shm", databasePath + "-wal" })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
