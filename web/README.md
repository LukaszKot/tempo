# Tempo web

The React web client (ADR-0001, ADR-0007, ADR-0008), built with Material UI. Node 24 or later.

```sh
npm ci
npm run dev          # http://localhost:5173
npm run lint
npm run format:check
npm run build
npm run e2e          # Playwright smoke test against the build, at desktop and phone widths
```

`npm run e2e` serves `dist/`, so run `npm run build` first. Run `npx playwright install chromium` once to get the browser.

CI (`.github/workflows/web.yml`) runs the same steps. Deployment to Azure Static Web Apps is described in `infra/README.md`.
