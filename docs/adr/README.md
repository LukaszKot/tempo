# Architecture Decision Records

Nygard format (Title/Status/Context/Decision/Consequences), following `platform`'s `docs/adr/template.md` (copied here as `template.md`). Every ADR is written with `Status: proposed` — only the user marks one `accepted`, `deprecated`, or `superseded by ADR-NNNN` (see `CLAUDE.md` § ADRs).

Tempo builds on `platform`'s ADRs (shared tenant ADR-0002, Container Apps environment ADR-0004, SQL server ADR-0005); those numbers refer to `platform`, not this list.

| ADR | Title | Status | Date | Jira |
|-----|-------|--------|------|------|
| [0001](0001-tempo-architecture.md) | Tempo architecture — hosting, data, clients, Timer Sync and offline sync | accepted | 2026-11-30 | PA-168 |
| [0002](0002-modular-monolith.md) | Modular monolith for the API | accepted | 2026-12-01 | PA-170 |
| [0003](0003-migrations-gate-api-rollout.md) | Migrations run as a Container Apps job before each API rollout | accepted | 2026-12-07 | PA-172 |
| [0004](0004-timer-state-model-and-vectors.md) | Timer domain model and the timer test-vector format | accepted | 2026-12-08 | PA-179 |
| [0005](0005-sharedkernel-ddd-building-blocks.md) | Tactical DDD building blocks in the SharedKernel | accepted | 2026-12-09 | PA-179 |
| [0006](0006-result-pattern.md) | Errors are Result values, not exceptions | accepted | 2026-12-09 | PA-179 |
| [0007](0007-web-app-and-swa-deployment.md) | Web app tooling and Static Web Apps deployment | accepted | 2026-12-13 | PA-173 |
| [0008](0008-material-ui-for-the-web-app.md) | Material UI for the web app's components and appearance | accepted | 2026-12-13 | PA-173 |
| [0009](0009-identity-registrations-and-sign-up-off.md) | Identity: External ID app registrations in Terraform, sign-up off, JWT bearer API | accepted | 2026-12-17 | PA-176 |
| [0010](0010-service-bus-integration-events.md) | Service Bus queue for module integration events | accepted | 2026-12-18 | PA-500 |
| [0011](0011-outbox-publisher-and-consumer.md) | Outbox, publisher and in-API consumer for integration events | accepted | 2026-12-20 | PA-501 |
| [0012](0012-accounts-and-isolation.md) | Accounts, account context and isolation | accepted | 2026-12-21 | PA-177 |
| [0013](0013-controllers-for-api-endpoints.md) | Controllers for API endpoints | accepted | 2026-12-21 | PA-177 |
| [0014](0014-commands-through-mediator-and-unit-of-work.md) | Commands through Mediator, with a unit of work that saves | accepted | 2026-12-21 | PA-177 |
| [0015](0015-ios-app-tooling-sign-in-and-testflight.md) | iPhone app: project, API client, sign-in gate and TestFlight | accepted | 2026-12-25 | PA-178 |
| [0016](0016-settings-and-tag-sync.md) | Settings and tags: sync protocol, presets and the web sign-in gate | accepted | 2026-12-27 | PA-180 |
| [0017](0017-web-timer-and-live-edits.md) | Editing a live timer, and where the web app keeps it | accepted | 2026-12-28 | PA-181 |
