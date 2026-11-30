# ADR-0001: Tempo architecture — hosting, data, clients, Timer Sync and offline sync

**Date**: 2026-11-30
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-168

## Context

Tempo is a Pomodoro timer with a native iPhone app and a responsive web app (`docs/design-spec.md`). There's one real user today, but the product is multi-user: every record belongs to the signed-in account in the shared Entra External ID tenant (`platform` ADR-0002). Each client works offline on a local copy and syncs Sessions, tags, settings and threads through the account. The live timer (TimerStatus) is shared between iPhone and web while Timer Sync is on, and the iPhone shows it on the Lock Screen and in the Dynamic Island.

Cost matters (see `CLAUDE.md`). `platform` already provides a shared Container Apps environment where apps scale to zero (ADR-0004) and a shared Azure SQL server with one free-tier database per app (ADR-0005). ADR-0004 also says long-lived client connections go through Azure SignalR Service rather than app replicas, because open connections keep replicas running.

The spec settles the stack: a .NET 11 API, React with MSAL on Static Web Apps (Free), and a SwiftUI iPhone app. This ADR records that stack and decides the open parts: the live timer transport, the offline sync protocol, how the Live Activity hears about web changes, and where the timer rules live.

## Decision

### Hosting and images
- The API is an ASP.NET Core app on **.NET 11**, running as **one container app with `minReplicas = 0`** in the shared environment (ADR-0004), deployed by Tempo's own Terraform through CI. .NET 11 shipped on 2026-11-10 as an STS release, supported until 2028-11-14 ([.NET support policy](https://learn.microsoft.com/en-us/dotnet/core/releases-and-support)). The upgrade to .NET 12 LTS (expected November 2027) is routine package-upgrade work.
- Images are pushed by CI to **GitHub Container Registry** (`ghcr.io/lukaszkot/tempo-api`). The package is made **public**, so the container app pulls it anonymously with no registry credentials. Public GHCR packages "can be pulled without authentication", but a new package starts **private** regardless of the repo's visibility ([GHCR visibility](https://docs.github.com/en/packages/learn-github-packages/configuring-a-packages-access-control-and-visibility)). Making it public is a one-time manual step, and it needs the owner's approval.
- ASP.NET Core data protection is configured explicitly, as ADR-0004 requires for .NET apps. The API authenticates with bearer tokens only, so a fixed key ring isn't needed across replicas; the setting is still made so that nothing depends on a replica's local keys.

### Data
- Tempo gets a **free-tier database on the shared SQL server** (ADR-0005). The API connects with its own **managed identity** (`Authentication=Active Directory Managed Identity`). `platform` creates the database user. EF Core migrations run inside Azure (e.g. a Container Apps job), not on GitHub runners.
- Every table carries the account id (the External ID user object id). The API enforces per-account scoping with EF Core global query filters.

### Clients and identity
- **Web**: React + MSAL on **Azure Static Web Apps (Free)**.
- **iPhone**: SwiftUI with MSAL, installed from Xcode (Developer Mode) or through **TestFlight internal testing**. Not on the App Store.
- Both clients sign in through the shared External ID tenant (Apple or email, with sign-up disabled). They call the API with access tokens, and the API validates them as a JWT resource server.

### Live Timer Sync transport: Azure SignalR Service (Free, Serverless mode), shared in `platform`
- `platform` provisions **one Azure SignalR Service instance, Free tier, Serverless mode**, shared by portfolio apps the same way as the environment and the SQL server. Tempo reads its endpoint from `platform`'s outputs. Tracked in PA-260, which blocks PA-183 (Timer Sync).
- In Serverless mode the service keeps the client connections, and no hub server connection is needed ([service modes](https://learn.microsoft.com/en-us/azure/azure-signalr/concept-service-mode)). So the API can stay at zero replicas while clients hold open WebSockets.
- Flow:
  1. The client calls the API's `POST /timer/negotiate`, which wakes the API if it's at zero. The API returns the service URL and an access token bound to the caller's account id, using the Management SDK.
  2. The client connects to SignalR Service directly.
  3. When the API accepts a TimerStatus change (`PUT /timer`), it saves it and then sends `timerChanged` to that **user** through the service's REST API. Every one of that account's connections receives it, including the sender's other tabs.
- Clients never send state over SignalR. Writes always go through the HTTP API. SignalR is a notification channel only.
- On connect, reconnect, foreground or tab visibility, a client calls `GET /timer` and doesn't rely on missed messages. So message loss is harmless.
- The API authenticates to the service with its managed identity (Entra ID RBAC on the SignalR resource), not an access key, wherever the Management SDK supports it.
- Free tier limits: 20 concurrent connections and 20,000 messages per day per unit, and 5 Free units per subscription per region ([service limits](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/azure-subscription-service-limits#azure-signalr-service-limits)). Tempo's own use is at most a handful of connections: one per open tab plus the foregrounded phone. Messages scale with timer actions (tens to hundreds a day).
- Clients: `@microsoft/signalr` on the web, and Microsoft's official Swift client (`dotnet/signalr-client-swift`) on iPhone ([Swift client](https://learn.microsoft.com/en-us/aspnet/core/signalr/swift-client)). The iPhone app holds a connection only while it's in the foreground; in the background, the Live Activity push below covers updates.

### Offline-first sync: local store per client, last write wins per record
- **Local stores:** the iPhone app uses SwiftData (SQLite); the web app uses IndexedDB. Each client reads and writes its local store first, and the UI never waits on the network.
- **Synced entities:** Sessions, tags, settings (one record per account), threads, and TimerStatus (one record per account).
- **Record metadata:**
  - `id`: a client-generated UUID, so records can be created offline.
  - `updatedAt`: set by the editing client's clock.
  - `deleted`: a tombstone flag; deletes are soft so they sync.
  - A server-maintained `version` (SQL `rowversion`).
- **Push:** a client sends its pending changes as a batched upsert. For each record, the server **keeps whichever copy has the newer `updatedAt`**. Ties go to the incoming write.
- **Pull:** a client asks for changes `since=<cursor>`, where the cursor is the highest `version` it has seen, and gets back every newer record, including tombstones. Being server-assigned, the cursor isn't affected by client clock skew. Only conflict resolution depends on client clocks.
- **TimerStatus** follows the same rule. With Timer Sync off, a client keeps its timer local and doesn't push it. Turning Timer Sync on pulls the server's copy first.

### Live Activity: ActivityKit push through APNs
- The iPhone app registers its Live Activity **push-to-update token**, plus its **push-to-start token** (iOS 17.2+), with the API.
- When the API accepts a TimerStatus change, it sends an ActivityKit push through APNs to update, start or end the Live Activity. This happens alongside the SignalR message. So a pause, skip or start on the web reaches the Lock Screen and Dynamic Island even while the iPhone app is suspended.
- Between pushes, the Live Activity counts down on its own from `willCompleteAt`, so a running timer needs no push per second.
- Live Activity pushes need a **token-based (.p8) connection to APNs**, using the `liveactivity` push type ([WWDC23: Update Live Activities with push notifications](https://developer.apple.com/videos/play/wwdc2023/10185/)). The .p8 key is a secret. It lives in Key Vault, the container app references it as a secret, and it's never committed. Which Key Vault holds it is an open question (see Risks).

### Timer rules: one .NET reference implementation plus a shared JSON test-vector suite
- The timer rules are the cycle, Long Break placement, skip/pause/interruptions, presets, thread switching and progressive-cycle steps. They are implemented in the **.NET domain** as the reference.
- A **language-neutral JSON test-vector suite** in the repo (e.g. `spec/timer-vectors/`) records cases as initial state + action (+ clock and random draw where relevant) → expected state. Randomness for the progressive cycle is injected, so vectors stay deterministic.
- The **TypeScript and Swift clients implement the rules natively**, because they must work offline. Their CI runs the same vectors, as do the .NET tests. A rule change is made in all three places in the same PR, together with its vectors.

## Alternatives Considered

### Timer Sync — Alternative 1: Polling `GET /timer` while the client is visible
- **Pros**: nothing extra to provision; no extra SDKs.
- **Cons**: each poll is an HTTP request, which wakes the API and resets its scale-down cooldown. A tab left open keeps a replica running all day, and that's billed. Latency equals the poll interval.
- **Why not**: works against scale to zero and is slower than a push.

### Timer Sync — Alternative 2: Server-sent events or WebSockets straight from the API
- **Pros**: no extra Azure resource; standard ASP.NET Core.
- **Cons**: an open stream holds a replica alive for as long as any client is connected, which is exactly what ADR-0004 routes to SignalR Service.
- **Why not**: contradicts ADR-0004 and costs compute while a tab is merely open.

### Timer Sync — Alternative 3: Azure Web PubSub
- **Pros**: also serverless, with raw WebSockets and no SignalR protocol.
- **Cons**: no first-party Swift client; the protocol layer would have to be written on both clients. It also departs from ADR-0004, which names SignalR Service.
- **Why not**: more client work for no cost benefit.

### Timer Sync — Alternative 4: SignalR Service owned by Tempo
- **Pros**: no dependency on a `platform` ticket.
- **Cons**: each app would provision its own, against the shared-platform pattern of ADR-0004 and ADR-0005. TaskHive needs one too.
- **Why not**: the owner chose to share it in `platform`.

### Offline sync — Alternative 1: Last write wins by server arrival order
- **Pros**: no dependence on client clocks.
- **Cons**: an edit made offline earlier overwrites a newer edit when the device reconnects later.
- **Why not**: offline-first makes late arrival normal. Client `updatedAt` reflects what the user did last.

### Offline sync — Alternative 2: Last write wins per field
- **Pros**: concurrent edits to different fields of the same record both survive.
- **Cons**: per-field timestamps on every entity, larger payloads, and more merge code in three languages.
- **Why not**: with one user on two devices, concurrent edits to one record are rare. Per record is enough.

### Offline sync — Alternative 3: CRDTs or a sync product
- **Pros**: automatic merging, with conflicts resolved by the data type itself.
- **Cons**: heavy, often JavaScript-centric, and a poor fit with EF Core and SQL as the system of record.
- **Why not**: far more than the data model needs.

### Live Activity — Alternative: Refresh only when the app is foregrounded
- **Pros**: no APNs integration and no secret to manage.
- **Cons**: a pause or skip on the web leaves the Lock Screen countdown wrong until the iPhone app is opened. A timer started on the web doesn't appear on the phone at all.
- **Why not**: an always-correct Lock Screen is the iPhone's main surface (design principle 1).

### Timer rules — Alternative 1: Server-authoritative only
- **Pros**: one implementation.
- **Cons**: the timer stops working offline; every action pays a round trip and a possible cold start.
- **Why not**: breaks "local first" (design principle 3).

### Timer rules — Alternative 2: Shared code (WASM or code generation from one source)
- **Pros**: one implementation runs everywhere.
- **Cons**: .NET WASM in the browser is a multi-MB download, and there's no practical path into Swift. Code generation needs its own toolchain.
- **Why not**: the rules are small. Three short implementations held together by one test suite are cheaper than the tooling.

### Images — Alternative: Azure Container Registry
- **Pros**: same cloud, managed-identity pull.
- **Cons**: Basic tier is billed monthly whether used or not.
- **Why not**: GHCR is free for public images, and the repo is public anyway.

## Consequences

### Positive
- **Idle cost stays at zero:** the API scales to zero, the database is free tier, SWA is Free, SignalR is Free, GHCR is free for public images, and APNs is free. The only fixed cost is the Apple Developer Program, which is already decided in the spec.
- **The API sleeps through open tabs:** an open tab or app doesn't keep it awake, because SignalR Service holds the sockets.
- **No secrets in config for Azure access:** the managed identity authenticates to SQL and SignalR. The one secret is the APNs key, and it's kept in Key Vault.
- **Consistent clients:** the clients behave the same offline and online, and the test vectors keep three timer implementations in agreement.

### Negative
- **Cold starts stack up:** the first request after idle waits for a Container Apps replica (ADR-0004) and then the database resuming (ADR-0005). Offline-first clients hide this for writes. A cross-device Timer Sync update after a long idle arrives late by that much.
- **Timer rules in three places:** each rule is implemented in three languages; each change needs three edits plus vectors.
- **Clock-dependent conflicts:** LWW uses client clocks, so a device with a wrong clock can win or lose conflicts incorrectly.
- **More moving parts in the API:** besides CRUD, it handles SignalR negotiate and broadcast, the sync endpoints, APNs token storage and push sending.
- **New dependency on `platform`:** Tempo depends on PA-260 for the shared SignalR Service.

### Risks
- **SignalR Free limits are shared:** 20 concurrent connections and 20,000 messages a day are shared with every app that uses the instance. If TaskHive plus Tempo outgrow them, the fix is Standard tier, which costs money and needs the owner's approval. Mitigation: clients connect only while foregrounded or visible.
- **The APNs key's Key Vault is undecided:** `platform` may provide a shared vault, or Tempo may own one. Decide before PA-194 (Live Activity). Until then, PA-194 is blocked on it.
- **Push-to-start tokens are unreliable:** developers report that the push-to-start token is sometimes never issued, or only once. Mitigation: the app also starts the Live Activity locally when it's foregrounded and the timer is running.
- **Clock skew:** mitigated by one user on Apple and modern browsers, which use network time. Revisit if LWW misorders edits in practice.
- **GHCR package visibility:** if the package is left private, the container app's image pull fails. Mitigation: make it public once, when T4 (PA-170) first pushes the image, with the owner's approval.
