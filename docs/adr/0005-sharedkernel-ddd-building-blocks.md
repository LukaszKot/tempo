# ADR-0005: Tactical DDD building blocks in the SharedKernel

**Date**: 2026-12-09
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-179

## Context

`CLAUDE.md` (PA-479) requires tactical DDD for all domain work: aggregates with their roots and identity, entities, value objects, invariants enforced on creation, and domain events. ADR-0002 reserves `Tempo.SharedKernel` for shared base types, but it is still empty, and TaskHive's SharedKernel offers no pattern to copy. The Timer module (PA-179) is the first module to need these types, and the Sessions and Settings modules will follow it.

## Decision

`Tempo.SharedKernel` provides them in its `Domain` folder (namespace `Tempo.SharedKernel.Domain`), the foundation classes of every module's Domain layer:

- **`Entity<TId>`**: an object with identity. Two entities are equal when they have the same type and the same `Id`.
- **`AggregateRoot<TId>`**: an entity that is the only entry point to its aggregate. It collects the domain events raised by its commands in `DomainEvents`. Each command checks the aggregate's invariants before the aggregate changes.
- **`IDomainEvent`**: something that happened in the domain, with `OccurredAt`. Events are immutable records named in the past tense.
- **`AccountId`**: the identity of the signed-in account, the Entra External ID object id (ADR-0001). It can't be empty. Every module keys its aggregates by it, so it lives here instead of in one module's Contracts.

Domain code is split into folders by kind, and namespaces follow the folders. Each module's Domain project has:
- `Aggregates/`: aggregate roots;
- `Entities/`: entities that aren't roots;
- `ValueObjects/`: value objects and the enums they use;
- `Events/`: domain events;
- `Services/`: domain services;
- `Errors/`: the module's errors.

A folder exists only once it has something in it. The SharedKernel's `Domain/` follows the same split, except that the base types (`Entity<TId>`, `AggregateRoot<TId>`, `IDomainEvent`) stay at its root.

Value objects have no base type. They are C# `record`s with get-only properties that check their invariants in their constructor or factory methods. Where a positional record's `with` expression could skip those checks, the record exposes no settable properties.

The domain doesn't dispatch events. The Application layer reads `DomainEvents` after a command and hands them on (to other modules through their Contracts, or to Timer Sync), then calls `ClearDomainEvents()`. That wiring is built by the first ticket that needs it.

## Alternatives Considered

### Alternative 1: A `ValueObject` base class with equality components
- **Pros**: Classic DDD pattern; explicit.
- **Cons**: C# records already give value equality and immutability, with less code.
- **Why not**: It duplicates a language feature.

### Alternative 2: No base types; each module rolls its own
- **Pros**: Nothing shared to change.
- **Cons**: Each module would implement identity, equality and event collection on its own, and the implementations would drift apart.
- **Why not**: The shared kernel exists for exactly this (ADR-0002).

### Alternative 3: A DDD library (e.g. a NuGet building-blocks package)
- **Pros**: Ready-made.
- **Cons**: An external dependency for about 60 lines, plus that library's conventions.
- **Why not**: Not worth the dependency at this size.

## Consequences

### Positive
- Every module models aggregates, entities and events the same way.
- The architecture tests already keep the SharedKernel free of module dependencies.

### Negative
- A change to a base type touches every module.

### Risks
- The SharedKernel can grow into a dumping ground. Mitigation: only DDD building blocks and identities shared by every module belong here. Anything else goes through a module's Contracts.
