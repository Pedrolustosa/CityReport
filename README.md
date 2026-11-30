# CityReport

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![Angular 22](https://img.shields.io/badge/Angular-22-DD0031)
![Tailwind CSS 4](https://img.shields.io/badge/Tailwind_CSS-4-06B6D4)
![SQLite](https://img.shields.io/badge/SQLite-EF_Core_10-003B57)

Full-stack foundation for an urban issue reporting app: authentication and authorization, user and role administration, address lookup (BrasilAPI and IBGE) and an interactive Leaflet map with place search and route calculation. The urban-occurrence domain (reports, categories, status workflow) is intentionally not included yet; this is the skeleton to build it on.

## Structure

```
CityReport/
├── CityReportServer/      .NET 10 solution (Clean Architecture)
│   ├── src/
│   │   ├── CityReport.API            controllers, ProblemDetails, rate limiting, Swagger (Development)
│   │   ├── CityReport.Application    custom CQRS, validators, handlers, interfaces
│   │   ├── CityReport.Domain         entities, enums, roles and permissions
│   │   ├── CityReport.Infrastructure EF Core + SQLite, Identity, email, location providers
│   │   └── CityReport.IoC            dependency registration and startup initialization
│   └── tests/
│       ├── CityReport.UnitTests
│       └── CityReport.IntegrationTests
└── CityReportClient/      Angular 22 app (zoneless, signals, Tailwind CSS v4, ngx-translate)
```

## Requirements

- .NET SDK 10
- Node.js 22+ and npm

## Running

Backend:

```bash
cd CityReportServer/src/CityReport.API
dotnet run
```

The API listens on http://localhost:5080 and Swagger UI is at http://localhost:5080/swagger (Development only). The SQLite database `cityreport.db` is created on first start and the default users are seeded.

Frontend:

```bash
cd CityReportClient
npm install
npm start
```

Open http://localhost:4200.

## Default users

| Role | Email |
| --- | --- |
| Admin | admin@cityreport.local |
| User | user@cityreport.local |

Passwords are never committed. In Development they are generated on first run and stored in the .NET user secrets; read them with:

```bash
cd CityReportServer/src/CityReport.API
dotnet user-secrets list
```

You can also generate them yourself with `./setup-secrets.sh` (or `setup-secrets.ps1` on Windows). Leaving a seed password empty skips creating that user.

## Secrets and configuration

| Key | Purpose |
| --- | --- |
| `Jwt:Secret` | Signing key, at least 32 characters. Required outside Development. |
| `Seed:Admin:Password`, `Seed:User:Password` | Passwords for the seeded users. |
| `Client:BaseUrl` | Frontend URL, used for CORS and the links in confirmation emails. |
| `ConnectionStrings:Default` | SQLite connection string. |
| `Email:*` | `Provider` is `Log` by default: confirmation emails are written to the API log instead of being sent. Set `Smtp` and the host settings to send real emails. |
| `Routing:ApiKey` | Optional OpenRouteService key. Without it the API uses Nominatim and OSRM. |

In production use environment variables with `__` as the separator; see `.env.example`.

Because the email provider is `Log` in development, find the confirmation link of a new account in the API console output, open it in the browser, then sign in.

## Authentication and authorization

- ASP.NET Identity with JWT bearer tokens; email confirmation is required before the first sign-in.
- Roles `Admin` and `User`. Permissions are stored as role claims and enforced with one authorization policy per permission. Admins can edit the `User` role from the Roles page; the `Admin` role is locked.
- Three wrong passwords lock the account for five minutes (403 `account_locked`); further attempts inside the window return 429 with `retryAfterSeconds`.
- Errors follow RFC 9457 ProblemDetails with a stable `code`, so the frontend translates every message.

## Location and maps

The API acts as a backend-for-frontend for third-party services, so the browser never calls them directly and no keys reach the client:

- Postal code lookup through BrasilAPI and states/municipalities through IBGE.
- Place search and reverse geocoding through Nominatim.
- Routing through OSRM (several public hosts with fallback), or OpenRouteService when `Routing:ApiKey` is set. Public transit is not supported yet and is shown as unavailable.

Public Nominatim and OSRM servers are shared infrastructure with usage limits; configure your own instance or an API key for anything beyond experimenting.

## Languages and themes

The UI is available in English (default), Portuguese (Brazil) and Spanish, with light and dark themes. Translation files are in `CityReportClient/public/i18n`; `npm run i18n:check` verifies that they stay in sync.

## Running the tests

```bash
cd CityReportServer
dotnet test

cd ../CityReportClient
npm test
```

## Verification status

The Angular application was built (development and production) and its 38 unit tests pass. The .NET solution, including both test projects, was written in an environment without NuGet access, so it has not been compiled or tested yet. Run `dotnet build` and `dotnet test` first and expect to fix a few compile errors or assertions; the points most likely to need attention are the Swagger bearer-scheme transformer (Microsoft.OpenApi 2.x types), the floating NuGet package versions, and the integration tests that depend on the generated configuration.

## Database

The schema is created with `EnsureCreated` on startup, which is enough for a skeleton. Before adding the occurrence domain, switch to EF Core migrations.
