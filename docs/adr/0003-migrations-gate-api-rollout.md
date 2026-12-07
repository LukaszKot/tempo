# ADR-0003: Migrations run as a Container Apps job before each API rollout

**Date**: 2026-12-07
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-172

## Context

Tempo's database is `sqldb-tempo`, a free-tier database on platform's shared SQL server (ADR-0001, platform ADR-0005). The server only accepts Entra authentication. Its firewall lets in Azure-hosted callers and the owner's IP, but not GitHub-hosted runners. `platform` creates the contained users (PA-278): `id-tempo-migrations` gets `db_owner`, and `id-tempo-api` gets no role.

ADR-0002 already settles that the `Tempo.Migrations` host runs as the manually triggered job `caj-tempo-migrate` (PA-171). PA-172 adds two requirements: CI runs that job and waits for it before activating a new API revision, and a failed migration stops the rollout. This ADR records how. It follows TaskHive ADR-0004, adapted to Tempo's separate migrations image.

## Decision

- **CI runs the migrations before the rollout.** The `deploy` job in `.github/workflows/api.yml`:
  1. points `caj-tempo-migrate` at the new `sha-` image of `tempo-migrations`;
  2. starts the job and polls the execution;
  3. updates `ca-tempo-api` only if the execution `Succeeded`.

  Otherwise the step fails and the old revision keeps serving. The job doesn't retry (`replica_retry_limit = 0`).
- **`Tempo.Migrations` applies every module's migrations in order, then exits.** An exception exits non-zero, which fails the execution. The API never migrates at startup.
- **Two identities, both connecting with `Authentication=Active Directory Managed Identity`.** No SQL passwords exist. Terraform sets `ConnectionStrings__Tempo` on the app and on the job, each with its own identity's client ID as `User Id`. The server FQDN and database name come from platform's outputs through GitHub Actions settings, so neither is committed.
- **The first migration grants the API least privilege.** It adds `id-tempo-api` to `db_datareader` and `db_datawriter`, so the running API can't change the schema. No migration can grant itself its first role, which is why `platform` gives `id-tempo-migrations` `db_owner`.
- **Each module owns a DbContext, a schema and a migrations history table in that schema.** Timer is first: schema `timer`, history table `timer.__EFMigrationsHistory`.

## Alternatives Considered

### Alternative 1: Migrate at API startup
- **Pros**: no job and no CI step.
- **Cons**: the new revision is already active when the migration runs, so a failure doesn't stop the rollout. The API identity would also need DDL rights, and every cold start would check migrations.
- **Why not**: it fails PA-172's requirement that a failed migration stops the rollout.

### Alternative 2: Run an EF bundle from the GitHub runner
- **Pros**: migration output lands directly in the CI log.
- **Cons**: the runner would have to be let through the server firewall for the run, and Tempo's CI identity would need DDL rights in the database.
- **Why not**: platform ADR-0005 says migrations run inside Azure, and this widens both network and database access for no gain.

## Consequences

### Positive
- A failed migration leaves production on the old revision and the old schema.
- The API's identity can read and write data but not change the schema.
- The job always runs the migrations built from the same commit as the API it's about to deploy.

### Negative
- Migration output lives in the job's logs (Log Analytics), not in the CI log. CI reports only the execution's status.
- Deploys wait for the job to start, and for the free database to resume if it's paused. That can take tens of seconds.

### Risks
- **The old revision runs against the new schema** between the migration and the rollout, and for good if the rollout fails. Migrations must stay backward compatible with the running API: add first, and remove only in a later release.
- **The first deploy after an infra change can race the Terraform apply.** Both workflows start on the same merge. If `deploy` runs before the apply has finished, re-run it.
