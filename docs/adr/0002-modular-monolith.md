# ADR-0002: Modular monolith for the API

**Date**: 2026-12-01
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-170

## Context

ADR-0001 settles how the API is hosted (one container app that scales to zero) but not how its code is organised. The API covers several areas with their own rules:

- the live timer, with its cycle rules, Timer Sync and Live Activity pushes;
- the history of Sessions, threads and tags that feeds the stats;
- the per-account settings.

Kept in one Domain/Application/Infrastructure set, these areas would tangle over time. TaskHive (TaskHive ADR-0001) already uses a modular monolith for the same reason, so following it keeps the portfolio's .NET backends alike.

## Decision

The API is a **modular monolith** with the same layout as TaskHive.

- Each module lives in `api/src/Modules/<Module>/` as four projects: `Tempo.<Module>.Domain`, `.Application`, `.Infrastructure` and `.Contracts`.
- Shared base types live in `api/src/BuildingBlocks/Tempo.SharedKernel`.
- There are **two hosts**, each its own image:
  - `api/src/Hosts/Tempo.Api` is the API (`ghcr.io/lukaszkot/tempo-api`, see ADR-0001). It runs as the container app.
  - `api/src/Hosts/Tempo.Migrations` applies the EF Core migrations (`ghcr.io/lukaszkot/tempo-migrations`). It runs as a manually triggered Container Apps Job (PA-171), because migrations run inside Azure (ADR-0001). It runs under its own identity, `id-tempo-migrations`, which owns the schema (`db_owner`, PA-278), so the API's identity keeps only the roles it needs.

Planned modules:

| Module | Covers |
| --- | --- |
| Timer | TimerStatus, the timer rules (the .NET reference of ADR-0001), Timer Sync negotiate and broadcast, Live Activity tokens and pushes |
| Sessions | Sessions, threads, tags, stats |
| Settings | The per-account settings record |

Each module is created by the first ticket that needs it, following the Timer example. The offline sync push and pull (ADR-0001) are implemented by each module for its own records. Whether clients get one combined sync endpoint is decided by the sync ticket.

Boundaries are enforced by `api/tests/Tempo.Architecture.Tests`:

- Domain depends only on SharedKernel.
- Application does not depend on Infrastructure.
- A module reaches another module only through that module's `Contracts`.
- SharedKernel depends on no module.

## Alternatives Considered

### Alternative 1: One Domain/Application/Infrastructure set
- **Pros**: Fewer projects; simpler solution.
- **Cons**: Boundaries are only namespaces, so nothing in the build stops one area reaching into another's internals.
- **Why not**: Several areas are planned, and project references make the boundaries visible and enforceable. It also differs from TaskHive for no gain.

### Alternative 2: Separate services per area
- **Pros**: Independent deployment and scaling.
- **Cons**: Several container apps, images and pipelines for one small app. Cross-service calls add cold starts on top of ADR-0001's.
- **Why not**: Costs more and adds latency for no benefit at this size. Modules can still be split out later, because they talk only through `Contracts`.

## Consequences

### Positive
- Areas stay separated as the API grows, and the build enforces it.
- Same layout and architecture tests as TaskHive, so patterns carry over between the two repos.
- Still one container app and one pipeline. The migrations image is a second build of the same solution, not a separate service.

### Negative
- Four projects per module instead of one layered set.

### Risks
- The architecture tests only see projects the test project references. Each new module's Infrastructure project must be added to `Tempo.Architecture.Tests.csproj`.
