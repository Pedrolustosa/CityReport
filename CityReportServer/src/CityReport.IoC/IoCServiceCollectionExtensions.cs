using CityReport.Application.Auth.Services;
using CityReport.Application.Common.Cqrs;
using CityReport.Application.Interfaces.Cqrs;
using CityReport.Application.Interfaces.Email;
using CityReport.Application.Interfaces.Identity;
using CityReport.Application.Interfaces.Location;
using CityReport.Application.Settings;
using CityReport.Infrastructure.Email;
using CityReport.Infrastructure.Identity;
using CityReport.Infrastructure.Location;
using CityReport.Infrastructure.Persistence;
using CityReport.Infrastructure.Seed;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CityReport.IoC;

public static class IoCServiceCollectionExtensions
{
    public static IServiceCollection AddCityReportServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddMemoryCache();

        AddSettings(services, configuration);
        AddPersistence(services, configuration, environment);
        AddIdentity(services);
        AddApplication(services);
        AddEmail(services);
        AddLocation(services);

        return services;
    }

    private static void AddSettings(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddOptions<AuthSettings>().Bind(configuration.GetSection(AuthSettings.SectionName));
        services.AddOptions<ClientSettings>().Bind(configuration.GetSection(ClientSettings.SectionName));
        services.AddOptions<EmailSettings>().Bind(configuration.GetSection(EmailSettings.SectionName));
        services.AddOptions<SeedSettings>().Bind(configuration.GetSection(SeedSettings.SectionName));
        services.AddOptions<RateLimitingSettings>().Bind(configuration.GetSection(RateLimitingSettings.SectionName));
        services.AddOptions<BrasilApiSettings>().Bind(configuration.GetSection(BrasilApiSettings.SectionName));
        services.AddOptions<IbgeSettings>().Bind(configuration.GetSection(IbgeSettings.SectionName));
        services.AddOptions<RoutingSettings>().Bind(configuration.GetSection(RoutingSettings.SectionName));
    }

    private static void AddPersistence(IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddDbContext<AppDbContext>((provider, options) =>
            options.UseSqlite(provider.GetRequiredService<IConfiguration>().GetConnectionString("Default")));

        var dataProtection = services.AddDataProtection().SetApplicationName("CityReport");
        if (!environment.IsDevelopment() && !environment.IsEnvironment("Testing"))
        {
            var keysPath = configuration["DataProtection:KeysPath"] ?? Path.Combine(AppContext.BaseDirectory, "keys");
            dataProtection.PersistKeysToFileSystem(new DirectoryInfo(keysPath));
        }
    }

    private static void AddIdentity(IServiceCollection services)
    {
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddOptions<DataProtectionTokenProviderOptions>()
            .Configure<IOptions<AuthSettings>>((options, auth) =>
                options.TokenLifespan = TimeSpan.FromHours(auth.Value.EmailConfirmationTokenLifespanHours));

        services.AddScoped<UserAccessReader>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserSessionValidator, UserSessionValidator>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<ILoginAttemptLimiter, LoginAttemptLimiter>();
        services.AddScoped<IdentitySeeder>();
    }

    private static void AddApplication(IServiceCollection services)
    {
        var assembly = typeof(Dispatcher).Assembly;

        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IConfirmationEmailService, ConfirmationEmailService>();

        var handlerTypes = assembly.GetTypes().Where(type => type is { IsClass: true, IsAbstract: false });
        foreach (var handlerType in handlerTypes)
        {
            var contracts = handlerType.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));
            foreach (var contract in contracts)
            {
                services.AddScoped(contract, handlerType);
            }
        }
    }

    private static void AddEmail(IServiceCollection services)
    {
        services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
        services.AddSingleton<LogEmailSender>();
        services.AddSingleton<SmtpEmailSender>();
        services.AddSingleton<IEmailSender>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<EmailSettings>>().Value;
            return string.Equals(settings.Provider, "Smtp", StringComparison.OrdinalIgnoreCase)
                ? provider.GetRequiredService<SmtpEmailSender>()
                : provider.GetRequiredService<LogEmailSender>();
        });
    }

    private static void AddLocation(IServiceCollection services)
    {
        services.AddHttpClient<IPostalCodeLookup, BrasilApiPostalCodeLookup>((provider, client) =>
            Configure(client, provider.GetRequiredService<IOptions<BrasilApiSettings>>().Value.BaseUrl, 10));
        services.AddHttpClient<IIbgeLocalityService, IbgeLocalityService>((provider, client) =>
            Configure(client, provider.GetRequiredService<IOptions<IbgeSettings>>().Value.BaseUrl, 10));

        services.AddHttpClient<NominatimGeocodingService>((provider, client) =>
        {
            var settings = provider.GetRequiredService<IOptions<RoutingSettings>>().Value;
            Configure(client, settings.GeocodingFallbackBaseUrl, settings.TimeoutSeconds);
        });
        services.AddHttpClient<OpenRouteServiceGeocodingService>((provider, client) =>
        {
            var settings = provider.GetRequiredService<IOptions<RoutingSettings>>().Value;
            Configure(client, settings.BaseUrl, settings.TimeoutSeconds);
        });
        services.AddHttpClient<OpenRouteServiceRoutingService>((provider, client) =>
        {
            var settings = provider.GetRequiredService<IOptions<RoutingSettings>>().Value;
            Configure(client, settings.BaseUrl, settings.TimeoutSeconds);
            client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", settings.ApiKey);
        });
        services.AddHttpClient(HttpClientNames.Osrm, (provider, client) =>
        {
            var settings = provider.GetRequiredService<IOptions<RoutingSettings>>().Value;
            client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(HttpClientNames.UserAgent);
        });

        services.AddTransient<DemoGeocodingService>();
        services.AddTransient<DemoRoutingService>();
        services.AddTransient<OsrmRoutingService>();

        services.AddTransient<IGeocodingService>(provider =>
        {
            if (HasApiKey(provider))
            {
                return provider.GetRequiredService<OpenRouteServiceGeocodingService>();
            }

            return provider.GetRequiredService<IHostEnvironment>().IsEnvironment("Testing")
                ? provider.GetRequiredService<DemoGeocodingService>()
                : provider.GetRequiredService<NominatimGeocodingService>();
        });

        services.AddTransient<IRoutingService>(provider =>
        {
            if (HasApiKey(provider))
            {
                return provider.GetRequiredService<OpenRouteServiceRoutingService>();
            }

            return provider.GetRequiredService<IHostEnvironment>().IsEnvironment("Testing")
                ? provider.GetRequiredService<DemoRoutingService>()
                : provider.GetRequiredService<OsrmRoutingService>();
        });
    }

    private static bool HasApiKey(IServiceProvider provider) =>
        !string.IsNullOrWhiteSpace(provider.GetRequiredService<IOptions<RoutingSettings>>().Value.ApiKey);

    private static void Configure(HttpClient client, string baseUrl, int timeoutSeconds)
    {
        client.BaseAddress = new Uri(baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/");
        client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        client.DefaultRequestHeaders.UserAgent.ParseAdd(HttpClientNames.UserAgent);
    }
}
