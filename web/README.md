# Tempo web

The React web client (ADR-0001, ADR-0007, ADR-0008), built with Material UI. Node 24 or later.

```sh
npm ci
npm run dev          # http://localhost:5173
npm run lint
npm run format:check
npm test             # Vitest unit tests
npm run build
npm run e2e          # Playwright tests against the build with a fake sign-in and API, at desktop and phone widths
```

`npm run e2e` serves `dist/`, so run `npm run build` first. Run `npx playwright install chromium` once to get the browser.

CI (`.github/workflows/web.yml`) runs the same steps. Deployment to Azure Static Web Apps is described in `infra/README.md`.

## Sign-in

The app signs in with MSAL against the shared External ID tenant (ADR-0009). It reads its settings at build time and won't start without them. For local development, put them in `web/.env.local`, which isn't committed:

```sh
VITE_AUTH_CLIENT_ID=<web_client_id output>
VITE_AUTH_AUTHORITY=https://lukaszkotplatform.ciamlogin.com/<tenant id>
VITE_API_SCOPE=<api_scope output>
VITE_API_BASE_URL=<API URL, e.g. https://<api_fqdn> or a local API>
```

`http://localhost:5173/` is a registered redirect URI, so sign-in works from `npm run dev`. PR previews can't sign in, so they show only the sign-in screen. Where the values come from is in `infra/README.md` (External ID tenant).
