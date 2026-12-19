# ADR-0010: Service Bus queue for module integration events

**Date**: 2026-12-18
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-500

## Context

Modules talk to each other only through their `Contracts` (ADR-0002). The first change that more than one module must react to is a new account. PA-177 creates an `Account` in the Accounts module and raises `AccountCreated`. Settings and Sessions then create that account's defaults. The owner decided this goes through an outbox to Azure Service Bus, with defaults eventually consistent, the same approach as TaskHive (PA-256, PA-257). The outbox, publisher and consumer are PA-501. This ADR covers the messaging infrastructure they run on.

ADR-0001 doesn't include a message broker, and it keeps idle cost at zero. The API scales to zero (`min_replicas = 0`). So when a message arrives, something has to wake it.

## Decision

Tempo owns one **Azure Service Bus namespace on the Basic tier**, with one queue, `integration-events`. The namespace and queue are in `infra/main/service_bus.tf`, applied by CI only.

### Namespace and queue

- The name is `sb-tempo-<random suffix>`, because namespace names are global. It lives in `rg-tempo`.
- It belongs to Tempo and isn't shared with TaskHive, the same as SignalR (ADR-0001).
- There's one queue for every module's integration events. Basic has no topics, so the API's consumer (PA-501) reads the queue and dispatches each event to the modules that handle it.
- The queue keeps Service Bus's defaults: a 1-minute lock, 10 deliveries before dead-lettering, and Basic's longest message time-to-live (14 days).

### Access is Entra only

- `local_auth_enabled = false`, so the namespace has no SAS keys or connection strings.
- `id-tempo-api` has three roles, each scoped to the queue:
  - **Azure Service Bus Data Sender**, for the outbox publisher;
  - **Azure Service Bus Data Receiver**, for the consumer;
  - **Azure Service Bus Data Owner**, for the scale rule. KEDA reads the queue's message count through Service Bus's management API, which needs Manage rights. Sender and Receiver don't include them: with only those roles, Container Apps revisions are reported to hang in "Processing". The scope is one queue, so the extra rights reach no further than the queue the API already sends to and receives from.
- The API gets the namespace's hostname and the queue name as plain settings, `ServiceBus__FullyQualifiedNamespace` and `ServiceBus__QueueName`. They aren't secrets.

### The API wakes on messages

`ca-tempo-api` has two scale rules:

- **`http`**: 10 concurrent requests, the same as the Container Apps default. Container Apps applies its default HTTP rule only when an app has no rules. Without this rule, requests would no longer wake the API once the queue rule is added.
- **`integration-events`**: a KEDA `azure-servicebus` rule on the queue, authenticated as `id-tempo-api`. KEDA checks the queue every 30 seconds, so a message wakes a stopped API within about 30 seconds plus the start-up time.

`min_replicas = 0` and `max_replicas = 1` are unchanged. A replica stops 300 seconds after the queue is empty and HTTP traffic has stopped.

### Cost

Basic has no base fee. It costs $0.05 per million operations (retail price in Poland Central, where `rg-tempo` and so the namespace are).

- KEDA's checks come to about 86,000 a month, if they are billed at all.
- The consumer receives only while a replica runs.
- Tempo's events number tens to hundreds a month.

That's well under a million operations a month, so the expected cost is **at most $0.05 a month**. Idle compute stays at zero.

## Alternatives Considered

### Alternative 1: Service Bus Standard tier
- **Pros**: topics and subscriptions, so each module could have its own subscription; duplicate detection; transactions.
- **Cons**: a base fee of about $10 a month, whether or not it's used.
- **Why not**: one queue and an in-API dispatcher are enough for a modular monolith in one process. PA-501 handles duplicates in the consumers.

### Alternative 2: Azure Storage Queues
- **Pros**: even cheaper, and `platform` already runs storage accounts.
- **Cons**: no dead-letter queue, a 64 KB message limit, and a different client and emulator from TaskHive's.
- **Why not**: the owner chose Service Bus, so that both portfolio backends use one approach.

### Alternative 3: In-process events, no broker
- **Pros**: no new resource, no cost, no delay.
- **Cons**: an event is lost if the API stops between saving the change and running the handlers. And nothing wakes a stopped API for work that hasn't run yet.
- **Why not**: the owner chose an outbox with a broker, so that delivery survives crashes and scale-to-zero.

### Alternative 4: A separate identity for the scale rule
- **Pros**: `id-tempo-api` would keep only Sender and Receiver.
- **Cons**: the scale rule's identity must also be attached to `ca-tempo-api`, so code in the container could still get its tokens. It adds one more identity.
- **Why not**: the separation would be mostly on paper.

## Consequences

### Positive
- Modules react to each other's events without any references beyond `Contracts`. Delivery survives crashes and a scaled-to-zero API.
- There are no keys to store or rotate.
- Idle cost stays at zero.

### Negative
- An event can take up to about 30 seconds plus a cold start to be handled while the API is stopped. PA-501 records how scaled-to-zero delivery behaves.
- `id-tempo-api` holds Data Owner on the queue, more than sending and receiving need.
- A message that nothing completes keeps a replica running, and billed, until it's dead-lettered.

### Risks
- **The scale rule can't authenticate.** RBAC can take minutes to propagate, so a revision created right after the role assignment may sit in "Processing". The container app depends on the Data Owner assignment. If the first revision still hangs, re-running the apply or restarting the revision once the role has propagated fixes it.
- **The subscription must have `Microsoft.ServiceBus` registered.** CI's identity is scoped to the resource group and can't register resource providers. The owner checks before the first apply.
- **Messages left in the queue.** Until PA-501 adds the consumer, nothing reads the queue. A test message keeps the API running until it's removed.
