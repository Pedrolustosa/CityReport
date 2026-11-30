# CityReport

![Version](https://img.shields.io/badge/version-0.0.0-blue?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwind-css&logoColor=white)
![SQLite](https://img.shields.io/badge/Sqlite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![Status](https://img.shields.io/badge/status-in_development-orange?style=for-the-badge)

> Report, track and understand urban issues in your city.

CityReport lets residents pin problems such as potholes, broken streetlights, uncollected garbage or flooding on a map, attach photos and follow the resolution. City staff triage the reports, move them through a clear workflow and measure how well the city responds. A final stage adds AI-assisted reporting and a time-lapse view of how the city changes.

## Table of contents

1. [Goals](#goals)
2. [Roadmap](#roadmap)
3. [Features](#features)
4. [Architecture](#architecture)
5. [Domain model](#domain-model)
6. [Roles and permissions](#roles-and-permissions)
7. [API overview](#api-overview)
8. [Getting started](#getting-started)
9. [Configuration and secrets](#configuration-and-secrets)
10. [Location and maps](#location-and-maps)
11. [AI features](#ai-features)
12. [Real-time notifications](#real-time-notifications)
13. [Internationalization and themes](#internationalization-and-themes)
14. [Security and privacy](#security-and-privacy)
15. [Testing](#testing)
16. [Project conventions](#project-conventions)
17. [Known limitations](#known-limitations)
18. [Contributing](#contributing)
19. [License](#license)

## Goals

- Give residents a fast way to report an issue: a few taps, a photo and a point on the map.
- Give city staff a triage board and indicators to prioritize by severity, community support and age.
- Keep citizens informed with a visible status history and notifications.
- Serve as a reference full-stack project: Clean Architecture, custom CQRS, ASP.NET Identity with JWT, a modern zoneless Angular app and a thorough test suite.

Non-goals: replacing an official municipal system, handling emergencies (always call local emergency services), or storing personal data beyond what the features need.

## Roadmap

Status legend: ✅ done · 🚧 in progress · 🗓️ planned

| Stage | Scope (front + back) | Status |
| --- | --- | --- |
| 0 | Foundation: authentication, email confirmation, roles and permissions, users and roles admin, profile with address, location services (postal code, IBGE, geocoding, routes), map, dashboard shell, i18n and themes | ✅ |
| 1 | Report an occurrence and follow your own reports (create, list, detail, edit while open) | 🗓️ |
| 2 | Photos and history (secure upload, gallery, event timeline) | 🗓️ |
| 3 | Occurrence map (clusters, heat layer, filters kept in the URL) | 🗓️ |
| 4 | Community interaction (comments, "me too" support, nearby duplicate suggestions) | 🗓️ |
| 5 | Administrative triage (status workflow, kanban board, bulk actions, priority score) | 🗓️ |
| 6 | Analytics dashboard (resolution time, categories, neighborhoods, trends) | 🗓️ |
| 7 | Real-time notifications (SignalR) | 🗓️ |
| 8 | City Pulse: AI photo triage and urban time machine | 🗓️ |

Each stage is a complete vertical slice (domain, API, UI, translations, tests) and is only considered done when build and tests pass on both sides.

## Features

### Available now (Stage 0)

- Account registration with email confirmation, sign-in with JWT, lockout after repeated failures and per-IP/per-account rate limiting.
- Admin and User roles; permissions edited from the UI and enforced with one authorization policy per permission.
- Users administration (list, activate, deactivate) and roles administration.
- Profile with phone number (international input) and address with postal-code lookup (BrasilAPI) and IBGE states and municipalities.
- Interactive map with place search, reverse geocoding and route calculation (car and motorcycle).
- Dashboard with user statistics.
- English, Portuguese (Brazil) and Spanish; light and dark themes.

### Planned

**Reporting (Stages 1–2)**
- Report form with category chips, title, description, severity, photos and a map picker with "use my location".
- Local draft saving so nothing is lost on a bad connection.
- "My reports" list with status badges and editing while a report is still open.
- Up to four photos per report, validated by content, with an accessible lightbox.
- Immutable event history shown as a timeline.

**Exploration (Stages 3–4)**
- Map of reports with marker clusters, severity heat layer and shareable filters (category, status, period, only mine).
- Accessible table alternative for the visible map items.
- Comments and a "me too" support button with optimistic updates.
- Suggestions of similar nearby reports before creating a duplicate.

**City operations (Stages 5–7)**
- Status workflow: Open → InReview → InProgress → Resolved, plus Rejected (with a mandatory note) and Reopened.
- Kanban triage board with drag and drop, bulk actions and a priority score (severity × support × age).
- Indicators: reports by category and status, mean and median resolution time, top neighborhoods, 90-day trend, reopening rate.
- Real-time notifications for status changes, new reports (triage) and comments.

**City Pulse (Stage 8)**
- Photo analysis suggests category, title, description and severity for the user to review.
- Time machine: replay how reports appear and get resolved over time, with a "pulse" layer highlighting areas that are getting worse, and export of the replay as a short video.

## Architecture

```
CityReport/
├── CityReportServer/                 .NET 10 solution
│   ├── src/
│   │   ├── CityReport.API            controllers, ProblemDetails, rate limiting, OpenAPI/Swagger (Development)
│   │   ├── CityReport.Application    custom CQRS, validators, handlers, interfaces, settings
│   │   ├── CityReport.Domain         entities, enums, state machine, roles and permissions
│   │   ├── CityReport.Infrastructure EF Core + SQLite, Identity, email, storage, location and AI providers
│   │   └── CityReport.IoC            dependency registration and startup initialization
│   └── tests/
│       ├── CityReport.UnitTests
│       └── CityReport.IntegrationTests
└── CityReportClient/                 Angular 22 app (zoneless, signals, Tailwind CSS v4)
    └── src/app/{core,shared,layout,pages}
```

Dependency rule: `API → Application → Domain ← Infrastructure ← IoC`.

Key decisions:

- **Custom CQRS.** `IDispatcher` sends commands and queries to `IRequestHandler<,>` implementations found by assembly scanning; FluentValidation runs inside the dispatcher, so every entry point validates the same way.
- **Stable error contract.** All failures are RFC 9457 ProblemDetails with a machine-readable `code`, optional `errors` per field, `traceId` and `retryAfterSeconds`. The client translates by code, never by message text.
- **Backend-for-frontend for third parties.** The browser never calls BrasilAPI, IBGE, Nominatim, OSRM or AI providers directly; keys stay on the server.
- **Permissions over roles.** Controllers authorize by permission policy; roles are just named sets of permissions.
- **Provider abstractions.** Email, file storage, routing, geocoding, real-time notifier and AI classifier are interfaces with real and fake implementations; the `Testing` environment uses fakes, so tests never hit the network.

## Domain model

```
User ──< Occurrence >── Category (enum)
              │
              ├──< Attachment
              ├──< OccurrenceEvent   (immutable history)
              ├──< Comment
              └──< Support           (one per user per occurrence)
```

Occurrence status transitions (enforced in the domain):

```
Open ──► InReview ──► InProgress ──► Resolved ──► Reopened ──► InProgress
  └────────┴──────► Rejected (note required)
```

Priority score used by the triage board: `severity × (1 + support count) × age factor`, computed by a single tested function.

## Roles and permissions

| Permission | User | Admin |
| --- | :---: | :---: |
| Profile.View / Profile.Update | ✅ | ✅ |
| Location.View / Search / Route | ✅ | ✅ |
| Occurrences.View / Create / UpdateOwn | ✅ | ✅ |
| Occurrences.Triage | | ✅ |
| Users.View / Update | | ✅ |
| Roles.View / Update | | ✅ |

The `Admin` role is locked; the `User` role can be adjusted from the Roles page.

## API overview

Base path `/api`. Authentication uses `Authorization: Bearer <token>`. Swagger UI is available at `/swagger` in Development.

| Area | Endpoints | Stage |
| --- | --- | :---: |
| Auth | `POST /auth/register`, `/auth/login`, `/auth/confirm-email`, `/auth/resend-confirmation`; `GET/PUT /auth/me` | 0 |
| Users and roles | `GET /users`, `PUT /users/{id}/status`, `GET /roles`, `PUT /roles/{name}/permissions` | 0 |
| Location | `GET /location/cep/{code}`, `/states`, `/states/{uf}/municipalities`, `/transport-modes`; `POST /location/geocode`, `/reverse-geocode`, `/routes` | 0 |
| Dashboard | `GET /dashboard/user-stats` | 0 |
| Occurrences | `POST /occurrences`, `GET /occurrences`, `GET /occurrences/mine`, `GET/PUT /occurrences/{id}` | 1, 3 |
| Attachments and history | `POST/DELETE /occurrences/{id}/attachments`, `GET /occurrences/{id}/events` | 2 |
| Social | comments, `PUT/DELETE /occurrences/{id}/support`, `GET /occurrences/nearby` | 4 |
| Triage | `PUT /occurrences/{id}/status`, `POST /occurrences/bulk-status`, `GET /triage` | 5 |
| Analytics | `GET /dashboard/occurrences` | 6 |
| Real time | SignalR hub `/hubs/notifications` | 7 |
| City Pulse | `POST /occurrences/analyze`, `GET /occurrences/timeline`, `GET /features` | 8 |

## Getting started

Requirements: .NET SDK 10 and Node.js 22+ with npm.

Backend:

```bash
cd CityReportServer/src/CityReport.API
dotnet run
```

The API listens on http://localhost:5080. The SQLite database is created on first start and the default users are seeded.

Frontend:

```bash
cd CityReportClient
npm install
npm start
```

Open http://localhost:4200.

### Default users

| Role | Email |
| --- | --- |
| Admin | admin@cityreport.local |
| User | user@cityreport.local |

Passwords are never committed. In Development they are generated on first run and saved in the .NET user secrets:

```bash
cd CityReportServer/src/CityReport.API
dotnet user-secrets list
```

Alternatively run `./setup-secrets.sh` (or `setup-secrets.ps1`). In Development the confirmation email is written to the API log; open the link it contains to activate a new account.

## Configuration and secrets

| Key | Purpose |
| --- | --- |
| `Jwt:Secret` | Signing key, at least 32 characters. Required outside Development. |
| `Seed:Admin:Password`, `Seed:User:Password` | Seed user passwords. An empty value skips that user. |
| `Client:BaseUrl` | Frontend origin for CORS and email links. |
| `ConnectionStrings:Default` | SQLite connection string. |
| `Email:*` | `Provider` `Log` (default) or `Smtp` with host, port, credentials and sender. |
| `Routing:ApiKey` | Optional OpenRouteService key; without it Nominatim and OSRM are used. |
| `Storage:Path` *(Stage 2)* | Directory for uploaded photos. |
| `Ai:Provider`, `Ai:*` *(Stage 8)* | `Bedrock`, `Anthropic` or empty to disable. |
| `DataProtection:KeysPath` | Persisted keys outside Development. |

In production use environment variables with `__` as separator; see `.env.example`.

## Location and maps

- Postal code lookup through BrasilAPI; states and municipalities through IBGE.
- Place search and reverse geocoding through Nominatim; routing through OSRM with host fallback, or OpenRouteService when a key is configured.
- Map tiles from OpenStreetMap. Public Nominatim and OSRM servers have usage policies and limits: use your own instance or a keyed provider beyond experimentation.
- Public transit routing is not supported and appears as unavailable.

## AI features

*(Stage 8, optional.)* When an AI provider is configured, users can analyze a photo while reporting.

- The server strips EXIF metadata (including GPS) before sending the image to the provider.
- The model output must match a strict JSON schema and use only known categories; anything else is discarded.
- Suggestions are never saved automatically: the user reviews and accepts each field.
- Text inside a photo is treated as data, never as instructions.
- Without credentials the feature is disabled and hidden; reporting works exactly the same.

## Real-time notifications

*(Stage 7.)* An authenticated SignalR hub pushes status changes to the report owner and supporters, new reports to the triage group and new comments to the owner. The client reconnects with exponential backoff and degrades silently if the connection is unavailable.

## Internationalization and themes

English (default), Portuguese (Brazil) and Spanish, with light and dark themes. Translation files live in `CityReportClient/public/i18n`; `npm run i18n:check` ensures all languages have the same keys and that every key used in code exists. Server errors are translated by `code` under `errors.*` and field validation under `validation.*`.

## Security and privacy

- Passwords hashed by ASP.NET Identity; lockout and rate limiting on sign-in; separate limits for registration and email resend.
- JWT with session validation on every request; permissions evaluated server-side only.
- Uploads validated by content type signature, stored under random names and served with `nosniff`.
- User comments are escaped and rendered as plain text.
- Report author details are never exposed to other residents.
- Photo EXIF data is removed before any external processing.
- No third-party API keys reach the browser.

## Testing

```bash
cd CityReportServer
dotnet test

cd ../CityReportClient
npm test
npm run i18n:check
```

Backend: xUnit unit tests (validators, handlers, state machine, services with stubbed HTTP) and integration tests with `WebApplicationFactory`, a temporary SQLite database, a capturing email sender and fake location, storage and AI providers. Frontend: Vitest unit tests for services, guards, validators and components.

## Project conventions

- English for code, messages and documentation.
- One type per file; no code comments.
- Every change ships with tests; every UI string exists in all three languages.
- Errors always carry a stable `code`.
- A stage is done only when `dotnet build`, `dotnet test`, `npm run build`, `npm test` and `npm run i18n:check` all pass.

## Known limitations

- The schema is created with `EnsureCreated`; switch to EF Core migrations before storing real data (planned together with Stage 1).
- SQLite is intended for development and small deployments; use a server database for production loads.
- Brazilian address services (BrasilAPI, IBGE) make the address form Brazil-oriented.
- Routing and geocoding depend on public services unless you configure your own.

## Contributing

1. Pick or open an issue that maps to a roadmap stage.
2. Create a branch, keep the change within one stage and follow the conventions above.
3. Run the full verification commands before opening a pull request.
4. Describe what changed, what was tested and what was not.

## License

To be defined by the repository owner.
