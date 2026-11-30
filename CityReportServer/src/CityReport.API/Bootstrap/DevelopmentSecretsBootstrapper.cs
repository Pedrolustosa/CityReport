using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace CityReport.API.Bootstrap;

public static class DevelopmentSecretsBootstrapper
{
    private const string JwtSecretKey = "Jwt:Secret";
    private static readonly string[] SeedPasswordKeys = ["Seed:Admin:Password", "Seed:User:Password"];

    public static void Ensure(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            return;
        }

        var generated = new Dictionary<string, string>();

        var jwtSecret = builder.Configuration[JwtSecretKey];
        if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.Length < 32)
        {
            generated[JwtSecretKey] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        }

        foreach (var key in SeedPasswordKeys)
        {
            if (string.IsNullOrWhiteSpace(builder.Configuration[key]))
            {
                generated[key] = CreatePassword();
            }
        }

        if (generated.Count == 0)
        {
            return;
        }

        var secretsId = typeof(Program).Assembly.GetCustomAttribute<UserSecretsIdAttribute>()?.UserSecretsId;
        if (!string.IsNullOrWhiteSpace(secretsId))
        {
            Persist(secretsId, generated);
            Console.WriteLine("Development secrets were generated and saved. Run 'dotnet user-secrets list' inside src/CityReport.API to see them.");
        }

        builder.Configuration.AddInMemoryCollection(generated!);
    }

    private static string CreatePassword() =>
        "Aa1!" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(12)).Replace('+', 'x').Replace('/', 'y').TrimEnd('=');

    private static void Persist(string secretsId, Dictionary<string, string> generated)
    {
        var path = GetSecretsPath(secretsId);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var existing = new Dictionary<string, JsonElement>();
        if (File.Exists(path))
        {
            try
            {
                existing = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(path)) ?? [];
            }
            catch (JsonException)
            {
                existing = [];
            }
        }

        var merged = new Dictionary<string, object>();
        foreach (var (key, value) in existing)
        {
            merged[key] = value;
        }

        foreach (var (key, value) in generated)
        {
            merged[key] = value;
        }

        File.WriteAllText(path, JsonSerializer.Serialize(merged, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string GetSecretsPath(string secretsId)
    {
        var root = OperatingSystem.IsWindows()
            ? Path.Combine(Environment.GetEnvironmentVariable("APPDATA") ?? string.Empty, "Microsoft", "UserSecrets")
            : Path.Combine(Environment.GetEnvironmentVariable("HOME") ?? string.Empty, ".microsoft", "usersecrets");
        return Path.Combine(root, secretsId, "secrets.json");
    }
}
