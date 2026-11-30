# CityReportClient

Angular 22 single-page application for CityReport (zoneless, signals, Tailwind CSS v4, ngx-translate, Chart.js, Leaflet).

```bash
npm install
npm start
```

The app is served at http://localhost:4200 and talks to the API at `http://localhost:5080/api` (see `src/environments/environment.ts`).

| Command | Purpose |
| --- | --- |
| `npm start` | Development server |
| `npm run build` | Production build (uses `src/environments/environment.production.ts`, API at `/api`) |
| `npm test` | Unit tests (Vitest) |
| `npm run i18n:check` | Verifies that en-US, pt-BR and es-ES have the same keys and that every key used in code exists |

Translations live in `public/i18n`. The default language is `en-US`.
