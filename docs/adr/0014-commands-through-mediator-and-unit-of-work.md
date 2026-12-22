# ADR-0014: Commands through Mediator, with a unit of work that saves

**Date**: 2026-12-21
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-177

## Context

PA-177's first application code saved changes itself: `ProvisionAccount` went through a repository that called `SaveChangesAsync`. As more use cases arrive, every handler would decide on its own when to save. That makes it easy to forget a save, or to save twice.

TaskHive solved this with commands dispatched through Mediator and a pipeline behavior that saves (TaskHive ADR-0008). The owner wants Tempo to work the same way.

## Decision

### Commands and handlers

- **Use cases are commands and queries** dispatched through [Mediator](https://github.com/martinothamar/Mediator) (`Mediator.Abstractions` and `Mediator.SourceGenerator` 3.x, MIT).
- **Messages** are records in the module's Contracts project and carry primitives, for example `ProvisionAccountCommand`.
- **Handlers** live in the module's Application project under `Commands/` and `Queries/`. They're public, because the source generator runs in the API host and must see them.
- The host lists each module's Contracts and Application assemblies in `AddMediator`.
- **Controllers and filters depend on `ISender`,** not on handlers.

### Chaining results

- **Handlers and domain factories chain steps with `OnSuccess`** (`Tempo.SharedKernel/Results/ResultExtensions`), as in TaskHive. It runs the next step only on success, and otherwise carries the first error through.
- **`OnSuccess` is for dependent steps,** where each one needs the previous step's value. A step can be an action, which keeps the result; a map to a plain value; or a call that returns another `Result<T>`.
- **`Result.Combine(a, b, ...)` is for independent results** that are all needed at the end. It succeeds when every result succeeds, and `OnSuccess` then uses their values. `Tag.Create` combines the title and the colour this way.
- **Several failures become one `Error`** (ADR-0006): the first failure's code, with every distinct message joined, as in TaskHive. People see everything that's wrong, but clients can match only on the first code.
- Code that acts on the failure itself, such as the dispatcher or `UnitOfWorkBehavior`, checks `IsFailure` instead.

### Data access

- **Each module's Application project defines `I<Module>DbContext : IUnitOfWork`** with its `DbSet`s. Handlers query and add through it; there are no repositories.
- The module's DbContext in Infrastructure implements the interface and is registered both as that interface and as `IUnitOfWork`.
- Application depends on EF Core, never on a database provider.

### Unit of work

- **`IUnitOfWork`** (`Tempo.SharedKernel/Persistence`) has a single member, `SaveChangesAsync`.
- **Handlers never call `SaveChangesAsync`.** `UnitOfWorkBehavior`, a pipeline behavior in the API host, runs for **commands only** (`IBaseCommand`). After the handler returns, it saves every `IUnitOfWork` in the scope.
- **Unlike TaskHive, a failed `Result` isn't saved.** If the command returns a `Result` with `IsFailure`, the behavior returns without saving, so a failure can't persist half-applied changes.
- **Queries never save.**
- **Integration event handlers** (ADR-0011) don't save either. The dispatcher saves the module's context with the inbox row, inside its transaction.
- **Lost unique-key races** surface as a `DbUpdateException` from the save. Only the host matches SQL Server error numbers. Today the one case is concurrent first requests in `AccountFilter` (ADR-0012), which counts as success.

## Consequences

- **Saving lives in one place.** A handler that forgets to save can't exist, and every command's changes, including outbox rows, commit in one `SaveChanges` per module context.
- **Contexts save one after another, without a shared transaction.** A command that changes two modules' contexts could commit one and fail the other. A handler should change only its own module, and other modules react through integration events.
- **Skipped changes stay tracked.** After a failed command, its changes are still in the scope's change tracker, so a later command in the same request would save them. One command per request avoids this. If a request ever sends several, it must not continue after a failure.
- **Two new packages,** and Application projects now reference EF Core.
- **Tests that call handlers directly** have to save themselves, as the pipeline would. `AccountIsolationFixture` saves every `IUnitOfWork` after each handler.
