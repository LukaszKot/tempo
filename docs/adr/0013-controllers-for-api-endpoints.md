# ADR-0013: Controllers for API endpoints

**Date**: 2026-12-21
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-177

## Context

The API had one endpoint, `GET /api/v1/me`, written as a minimal API on a `/api/v1` route group (PA-176). PA-177 added an endpoint filter to that group to set the account for each request (ADR-0012). T14, T20 and later tickets add many more endpoints, so the style they follow should be settled now. The owner prefers controllers.

## Decision

- API endpoints are **ASP.NET Core controllers**: `[ApiController]` classes deriving from `ControllerBase`, in `Tempo.Api/Controllers/`, routed under `api/v1/...` with attribute routing.
- **Authorization** applies to all controllers at once: `app.MapControllers().RequireAuthorization("ApiUser")`.
- **Cross-cutting request logic** is an MVC filter, registered globally in `AddControllers` and kept in `Tempo.Api/Filters/`. The first is `AccountFilter`, which sets `AccountContext` and provisions the account (ADR-0012).
- **Infrastructure routes stay as `Map*` calls,** outside the controllers and their authorization. These are `/health` and the OpenAPI document.

## Consequences

- Every controller is authorized and account-scoped by default. An anonymous or account-free endpoint has to opt out explicitly, so the exception is visible in review.
- The OpenAPI document is built from the controllers through ApiExplorer, so `Microsoft.AspNetCore.OpenApi` stays.
- The tests are unchanged: they call the API image over HTTP (see `Tempo.IntegrationTests`), so they don't depend on how endpoints are written.
