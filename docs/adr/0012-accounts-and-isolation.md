# ADR-0012: Accounts, account context and isolation

**Date**: 2026-12-21
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-177

## Context

Every Tempo user has one account, identified by their External ID object id (`oid`). Nobody signs up inside Tempo (ADR-0009), so the account has to come into being on the first authenticated request. Each new account starts with defaults from the design spec: the tags Work, Personal and Study, one thread, and the default timer settings.

Accounts must never see each other's data. A `Where(x => x.AccountId == ...)` in every query is easy to forget, so isolation has to be structural.

ADR-0002 lists the modules, and has no module that owns the account. ADR-0010 and ADR-0011 give the modules an outbox and a queue for integration events, and leave `AccountCreated` as the first event.

## Decision

### Three new modules

This ADR adds to ADR-0002's module table, rather than editing it:

| Module | Schema | Owns |
| --- | --- | --- |
| Accounts | `accounts` | `Account` (id = `oid`, email, display name) |
| Settings | `settings` | `AccountSettings`, one per account |
| Sessions | `sessions` | `Tag` and `Thread`, plus `Session` later (T20) |

Each module follows Timer's layout: Domain, Application, Infrastructure and Contracts projects, its own DbContext, schema and migrations history table (ADR-0003). A module's domain tests sit next to its Domain project, as `Tempo.<Module>.Domain.Tests`. Tests that span modules stay in `api/tests`.

### Domain model

- **Accounts**:
  - `Account : AggregateRoot<AccountId>`. Email and display name are nullable strings, because Apple can hide the email or give a relay address.
  - They are stored once, at creation, and aren't refreshed on later sign-ins.
  - `Account.Create` raises the domain event `AccountCreated`.
  - The module maps that event to the integration event `AccountCreatedEvent(Guid AccountId, DateTimeOffset OccurredAt)`, type `accounts.account-created`, in `Tempo.Accounts.Contracts`.
- **Settings**:
  - `AccountSettings : AggregateRoot<AccountId>`, with value objects `PhaseDuration` (1–90 minutes) and `CycleLength` (1–10).
  - `CreateDefault` gives Session 25, Short Break 5, Long Break 30, cycle 4, with Start Breaks automatically, Start Sessions automatically, Timer Sync and Progressive cycle all off.
  - Settings owns its own `PhaseDuration` and `CycleLength` rather than sharing Timer's. Domain projects can't reference each other (ADR-0002), and the SharedKernel holds only building blocks (ADR-0005). Timer will read settings through `Tempo.Settings.Contracts`.
  - Only these settings exist for now. T14 adds sounds, appearance and the rest.
- **Sessions**:
  - `Tag : AggregateRoot<TagId>` has `AccountId`, `TagTitle` (non-empty, trimmed), `TagColor` (`#RRGGBB`) and an order. Presets arrive with T14.
  - `Thread : AggregateRoot<ThreadId>` has `AccountId`, `ThreadPosition` (1–9), an optional name and an archived flag. Position is unique per account.
  - The default tags, in order 0, 1 and 2, are **Work `#1E88E5`**, **Personal `#43A047`** and **Study `#FB8C00`**. The spec doesn't give colours, so these are proposed here.
  - The default thread is position 1, unnamed and not archived.

### Account context

`Tempo.SharedKernel.Accounts.AccountContext` (ADR-0011) holds the account for the current scope. It gains `Id`, which throws if no account is set. A query that runs without an account is a bug, so it fails loudly instead of returning nothing or everything.

The account is set in two places, and only from trusted sources:

- **HTTP:** `AccountFilter`, an MVC action filter that runs for every API controller (ADR-0013), reads `oid` from the validated token. A route, query string or body never sets the account.
- **Messages:** the dispatcher sets it from the message's `AccountId` property, as in ADR-0011.

### Query filters

- Every module DbContext takes `AccountContext` and puts a named query filter, `"Account"`, on every account-owned entity: `e => e.AccountId == accountContext.Id`. `Account` and `AccountSettings` are filtered on their id, which is the `AccountId`.
- EF Core evaluates the filter's account per query, so one cached model serves every account.
- New entities take their `AccountId` from `AccountContext`, never from input. Updates and deletes have to load the row first, or use `ExecuteUpdate`/`ExecuteDelete`, both of which apply the filter. So a write can't reach another account's row.
- A model test requires the `"Account"` filter on every entity of every module DbContext, except the outbox and inbox tables. TimerStatus and Session get it automatically when their tickets add them.

### Provisioning

1. `AccountFilter` sets the account from `oid`, then sends `ProvisionAccountCommand` with `email` and `name` from the token (ADR-0014).
2. `ProvisionAccountHandler` checks the database on every request and adds the account if it doesn't exist. The unit of work saves it.
   - A concurrent first request can lose the insert race. `AccountFilter` treats that duplicate key as success, clears the Accounts change tracker, and lets the request continue.
3. The `Account` row and its outbox row commit together (ADR-0011).
4. Settings and Sessions each handle `AccountCreatedEvent`. Settings adds the default settings. Sessions adds the three tags and thread 1. Each handler does nothing if its defaults already exist, on top of the inbox dedupe.

## Consequences

- **Eventually consistent defaults:** an account's tags, thread and settings appear shortly after its first request, not within it. Clients must tolerate an empty list for a moment after the first sign-in. T14 and T20 can fall back to the spec defaults when settings aren't there yet.
- **Isolation is enforced in one place per DbContext,** and the model test keeps it from being forgotten.
- **`IgnoreQueryFilters()` is the only way around the filter.** It shouldn't appear in module code. Anything that legitimately needs it, such as cross-account housekeeping, gets its own ADR.
- **The API needs the database on every `/api/v1` request:** one primary-key lookup to check that the account exists. A per-replica cache could skip it, but it was left out to keep things simple. The integration tests now run the API image with SQL, migrations and Service Bus.
- **Cross-account tests:** later tickets add one row per new entity to the persistence isolation tests, and one case per endpoint to the API cross-account tests.
