# ADR-0011: Outbox, publisher and in-API consumer for integration events

**Date**: 2026-12-20
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-501

## Context

ADR-0010 gives Tempo one Service Bus queue, `integration-events`, and a KEDA rule that wakes the API when a message arrives. Nothing writes to the queue or reads from it yet. PA-177 is the first ticket that needs it: the Accounts module raises `AccountCreated`, and Settings and Sessions create the account's defaults.

The delivery has to survive a crash between saving a change and sending its event, and the API scales to zero. Basic has no topics or duplicate detection (ADR-0010), so one queue fans each event out to every module that handles it, and duplicates are handled by the consumer.

ADR-0005 left the wiring of domain events to the first ticket that needs it.

## Decision

A new building block, `Tempo.Messaging`, holds the outbox, the publisher and the consumer. Modules see only a few types in `Tempo.SharedKernel`.

### Types in the SharedKernel

- **`Messaging/IIntegrationEvent`**: an event another module can react to. It has `AccountId` (a `Guid?`), the account the event belongs to, if any.
- **`Messaging/IIntegrationEvent<TSelf>`**: adds `static abstract string EventType`, a stable name like `accounts.account-created`. Renaming the record doesn't change the name on the wire.
- **`Messaging/IIntegrationEventHandler<TEvent>`**: `Task<Result> HandleAsync(TEvent integrationEvent, CancellationToken)`. A failed `Result` counts as a failure (ADR-0006).
- **`Domain/IAggregateRoot`**: the non-generic view of `AggregateRoot<TId>` (`DomainEvents`, `ClearDomainEvents()`), so code outside the domain can collect events from any aggregate.
- **`Accounts/AccountContext`**: a scoped holder for the account the current unit of work runs for.

Integration events are records in the publishing module's `Contracts`. Payloads use plain types (`Guid`, not `AccountId`), so they serialise as JSON.

### Writing: domain events become outbox rows

- Each publishing module's DbContext has an `OutboxMessages` table in its own schema (`modelBuilder.ApplyOutbox()`). The columns are `Id` (a UUIDv7, used as the Service Bus `MessageId`), `Type`, `Payload` (JSON), `AccountId`, `OccurredAt`, `SentAt` and `Attempts`.
- The module implements `IIntegrationEventMapper<TContext>` in its Infrastructure. It maps a domain event to the integration events, if any, that other modules see.
- An EF Core interceptor runs before every `SaveChanges` of that context. It collects the domain events of the tracked aggregates, maps them, adds outbox rows to the same context and clears the events. The rows commit with the change that raised them, or not at all.
- Domain events with no mapping are dropped. Nothing else dispatches domain events yet.

A module registers this with `services.AddOutbox<TContext, TMapper>()` and `options.UseOutbox<TContext>(serviceProvider)` on its DbContext.

### Publishing

- One publisher per publishing module runs as a hosted service. It sends unsent rows, oldest first and 50 at a time, then sets `SentAt`.
- It runs at start-up, right after any save that added outbox rows, and every 30 seconds.
- A failed send increments `Attempts`. The row is retried on the next run.
- If the API stops between sending and setting `SentAt`, the row is sent again. Delivery is at least once.
- `max_replicas` is 1 (ADR-0001), and each module has one publisher loop, so rows aren't locked. A second replica would need row locking.

### Consuming

- A hosted service in the API reads the queue with a `ServiceBusProcessor`: peek-lock, one message at a time, completed by hand.
- Each message goes to every handler registered for its `Subject`. Modules register handlers in their Infrastructure with `services.AddIntegrationEventHandler<TEvent, THandler, TContext>()`. `TContext` is the module's DbContext.
- Each handler runs in its own DI scope. If the message has an `AccountId`, the scope's `AccountContext` is set to it before the handler runs, so account-scoped query filters apply (PA-177).
- Each consuming module's DbContext has an `InboxMessages` table (`modelBuilder.ApplyInbox()`), keyed by message ID and handler. A handler runs in a transaction on its module's DbContext: if the inbox already has its row, it's skipped; otherwise the handler's changes and the inbox row commit together.

The outcome for the message:

| Case | Outcome |
| --- | --- |
| Every handler succeeded, or had already run | Completed |
| A handler failed, or threw | Left unsettled, so it's delivered again when its 1-minute lock expires. Handlers that succeeded are skipped then. After 10 deliveries, about 10 minutes, Service Bus dead-letters it (ADR-0010). |
| No handler for the type | Completed and logged |
| The payload, the message ID or the account ID can't be read | Dead-lettered at once |

### Configuration

`AddTempoMessaging(configuration)` reads the `ServiceBus` section:
- `FullyQualifiedNamespace`, `QueueName` and `ClientId` in Azure. It authenticates as `id-tempo-api` with `ManagedIdentityCredential`. `ServiceBus__ClientId` is a new plain setting on `ca-tempo-api`.
- `ConnectionString` only for the emulator in tests.

Without a queue name and a namespace or connection string, the publisher and consumer don't run. Outbox rows are still written and wait for a configured host. That keeps the API starting in tests that don't need Service Bus.

### Behaviour while the API is scaled to zero

- **Outbox rows** are written during requests, so the API is running and publishes them within a moment. If sending fails, the row waits. When the replica stops, it waits until the API next starts, on an HTTP request or a queue message, and the start-up run sends it. That late delivery is accepted.
- **Queued messages** wake a stopped API through KEDA, which checks every 30 seconds (ADR-0010). An event is handled within about 30 seconds plus a cold start.
- **A replica that stops mid-message** doesn't complete it. Its lock expires after a minute and the message is delivered again. The inbox skips the handlers that had already committed.

## Alternatives Considered

### Alternative 1: The application writes outbox rows explicitly
- **Pros**: Domain events and integration events stay fully separate; no interceptor.
- **Cons**: Every command has to remember to write its integration events.
- **Why not**: The owner chose mapping from domain events, so an event can't be forgotten.

### Alternative 2: Idempotent handlers, no inbox
- **Pros**: No inbox tables.
- **Cons**: One queue fans out to several handlers. When one fails, the others run again on redelivery, so every handler has to be idempotent by design.
- **Why not**: The owner chose a per-module inbox, so handlers need no special care.

### Alternative 3: One shared outbox table
- **Pros**: One publisher.
- **Cons**: Modules have their own DbContexts and schemas (ADR-0003). A shared table can't be in the same transaction as a module's change without sharing connections across contexts.
- **Why not**: The outbox exists for that transaction.

## Consequences

### Positive
- Events can't be lost between a change and its delivery. A crash means a resend, and the inbox absorbs it.
- Modules depend only on SharedKernel interfaces and other modules' `Contracts`.
- A module adds publishing or handling with two registrations and two model calls.

### Negative
- Delivery is eventually consistent. Defaults created by handlers can appear up to about 30 seconds plus a cold start after the change, longer if sending failed.
- Every publishing or consuming module carries outbox or inbox tables and their migrations.
- Nothing deletes sent outbox rows or old inbox rows yet. A follow-up ticket covers it.

### Risks
- **A second replica** would double-send outbox rows. The inbox makes that harmless, but it costs operations. Row locking is needed before `max_replicas` goes above 1.
- **A handler that always fails** keeps its message, and so a replica, alive for about 10 minutes before dead-lettering (ADR-0010). Abandoning instead would use up the 10 deliveries within seconds, so a short outage of anything a handler depends on would dead-letter the message.
- **Outbox rows that never send**, such as a payload over Basic's 256 KB limit, are retried on every run. If 50 of them pile up, newer rows wait behind them. A follow-up ticket covers it with the cleanup.
