# ADR-0007: Web app tooling and Static Web Apps deployment

**Date**: 2026-12-13
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-173

## Context

ADR-0001 puts the web client on React with MSAL, hosted on Azure Static Web Apps (Free). PA-173 adds the first version of it: a shell with three sections (Timer, Statistics, Settings), Light, Dark and System appearance, a Static Web App created by Terraform, a CI deploy on merge to `main`, preview environments on PRs, and a Playwright smoke test at desktop and phone widths.

Several choices aren't settled by ADR-0001:
- the build tooling and the test stack;
- how the responsive navigation switches between layouts;
- where the appearance choice lives before synced settings exist (PA-180);
- how CI gets the deployment token without the repo or its public logs holding it;
- what CI does before Terraform has created the Static Web App.

## Decision

- **Tooling.**
  - The app is built with Vite, React and TypeScript, using npm, in `web/`. It's a client-only SPA, so there's no framework server.
  - Routing uses React Router in declarative mode: `/` (Timer), `/statistics` and `/settings`. `public/staticwebapp.config.json` falls back to `/index.html` so deep links load.
  - Tests use Vitest (jsdom) for units, and Playwright (Chromium) for end-to-end tests against `vite preview`. The smoke test runs as a `desktop` project at 1280×800 and a `phone` project at 390×844.
  - CI also runs oxlint, which is the Vite template's linter, and `prettier --check`, matching `dotnet format --verify-no-changes` on the API.
- **Layout.** There's one `<nav>`. At 768px and wider it's a bar at the top. Narrower than that, a CSS media query turns it into a tab bar fixed to the bottom, padded for the safe area. Both layouts are the same markup.
- **Appearance.**
  - The choice is System, Light or Dark. It's saved in `localStorage` under `tempo.appearance`, and any other stored value reads as System.
  - The resolved theme is set as `data-theme` on `<html>`, and CSS variables and `color-scheme` follow it. System follows `prefers-color-scheme` and updates live.
  - PA-180 moves the choice into the synced settings record.
- **Static Web App.**
  - `infra/main/static_web_app.tf` creates `stapp-tempo-web`: Free tier, preview environments on, in `westeurope`, because Static Web Apps only runs in a few regions.
  - Terraform ignores `repository_url` and `repository_branch`, which an API-token deploy writes back.
- **Deploy.**
  - `.github/workflows/web.yml` builds and tests once, then uploads the built `dist/` with `Azure/static-web-apps-deploy` (`skip_app_build`). The site that's deployed is the one that was tested.
  - The deploy job signs in with the existing OIDC identity (Contributor on `rg-tempo`, with `main` and `pull_request` federated credentials). It reads the deployment token with `az staticwebapp secrets list` and masks it before using it. The token isn't stored in the repo or in GitHub settings.
  - Merges to `main` deploy to production. Same-repo PRs deploy to a preview environment, and a `close-preview` job removes it when the PR closes.
  - Dependabot PRs and PRs from forks don't deploy, because they can't use OIDC.
- **Before the app exists.** If `az staticwebapp show` doesn't find `stapp-tempo-web`, the deploy job writes a notice and ends successfully. This covers the PR that creates the app (Terraform applies only on merge), and a merge whose web deploy races the apply. Re-run the job once the apply is done.

## Alternatives Considered

### Alternative 1: Deployment token as a GitHub secret
- **Pros**: simpler workflow, no Azure sign-in in the web workflow.
- **Cons**: a long-lived credential that someone copies by hand after the first apply and has to rotate by hand.
- **Why not**: the OIDC identity can already read the token. Reading it per run removes the manual step and the stored secret.

### Alternative 2: Let the deploy action build the app (Oryx)
- **Pros**: no artifact step.
- **Cons**: the app is built twice, once for the tests and once for the deploy, with a different toolchain than the one tested.
- **Why not**: deploying the tested `dist/` is simpler to reason about.

### Alternative 3: Two PRs, Terraform first
- **Pros**: the web PR could show a working preview.
- **Cons**: breaks the one-PR-per-ticket rule for a one-off ordering problem.
- **Why not**: skipping when the app is missing handles it inside one PR. Preview environments are first verified on the next web PR.

### Alternative 4: Separate top-nav and tab-bar components
- **Pros**: each layout can diverge freely.
- **Cons**: two navigation trees to keep in sync and to hide or show.
- **Why not**: the two layouts differ only in position and styling, which CSS handles.

## Consequences

### Positive
- No deployment credential exists outside Azure.
- Every web PR gets a preview URL. The smoke test runs before anything deploys.
- Later web tickets (PA-176 MSAL, PA-180 settings, PA-181 timer) build on fixed routes, a fixed layout and fixed theme variables.

### Negative
- The PR that creates the Static Web App can't show its own preview.
- The appearance choice doesn't sync between devices until PA-180.

### Risks
- The Free tier allows 3 preview environments. Leftover environments from PRs closed without the `close-preview` job (for example, when Actions is down) can block new previews. Delete them in the portal or with `az staticwebapp environment delete`.
- PRs from forks get no preview, because the deploy job is skipped for them. The repo has a single contributor, so this is accepted for now.
