# ADR-0016: Settings and tags: sync protocol, presets and the web sign-in gate

**Date**: 2026-12-27
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-180

## Context

ADR-0001 decided that each client keeps a local store and syncs with last write wins per record. It described the push, the pull cursor and tombstones, but no code existed. PA-180 is the first ticket with synced data: the account's settings and its tags. Threads (PA-184) and Sessions (PA-186) will follow the same protocol, so its details are settled here.

These choices were also open:
- what a tag preset does to the user's own settings;
- which end-of-phase sounds exist, since the spec says only "sound list + volume";
- when the web app starts to require sign-in, which ADR-0009 left to "onboarding or the first account-scoped data".

## Decision

### Sync protocol

- **Last write wins per record,** on the client's `updatedAt`. A tie goes to the incoming write. A stale write is a successful no-op, not an error.
- **Timestamps travel as Unix milliseconds** (`int64`). .NET, JavaScript and Swift disagree on how many fraction digits an ISO 8601 string may have.
- **A client stamps an edit with `max(now, record.updatedAt + 1)`.** A slow clock then can't lose an edit to a version the user was looking at. This narrows ADR-0001's clock-skew risk to edits made on two devices that haven't seen each other's change.
- **Defaults are stamped with the Unix epoch,** so any real edit beats them, even one made before the defaults arrive.
- **The pull cursor is an opaque string.** The server:
  1. reads `MIN_ACTIVE_ROWVERSION()` as the upper bound;
  2. returns the rows whose `rowversion` is at least the client's cursor and below that bound;
  3. returns the bound as the next cursor.

  This amends ADR-0001's "highest `version` it has seen". SQL Server assigns a `rowversion` when a row is written, not when it commits, so a client could otherwise move past a row whose transaction commits late and never receive it.
- **Deletes are tombstones** (`deleted: true`). They're kept for good for now.
- **Clients create record IDs.** They're lowercase UUIDs, as the API writes them.
- **Conflicting writes at the same moment** (a changed `rowversion` or a duplicate key) return 409. The client keeps the change pending and sends it again at its next sync.

### Endpoints

| Endpoint | Behaviour |
|---|---|
| `GET /api/v1/settings` | The account's settings, or the defaults if they haven't been created yet |
| `PUT /api/v1/settings` | Upsert; returns the winning record |
| `GET /api/v1/tags/changes?since=` | `cursor` and the changed tags, including tombstones |
| `POST /api/v1/tags/changes` | Batched upsert, all or nothing |

- **Settings are a single record,** so they need no cursor.
- **A setting left out of the `PUT` stays unchanged.** Keys for one platform are ignored on the other this way: a client doesn't send the keys it doesn't know. It already protects `timerSync` and `progressiveCycle`, which no client edits yet.
- **Invalid input returns a 400 problem** with the `Error`'s code (ADR-0006) in `code`.
- **JSON numbers are strict.** ASP.NET Core otherwise also accepts numbers as strings and says so in the OpenAPI document, which gives the Swift client a union type for every integer.
- **A nullable object is described as an optional property.** .NET writes it as `oneOf: [null, …]`, and the Swift generator silently leaves such a property out, so a tag's preset would never reach the iPhone. Clients may send `null` or leave the property out; both mean no preset.

### Domain model

- **Settings:** `AccountSettings` gains two `PhaseEndSound`s (a sound and a volume from 0 to 100), an `Appearance` and `UpdatedAt`. `Change` applies an edit.
- **Sessions:** `Tag` gains an optional `TagPreset`, `UpdatedAt` and `IsDeleted`. `Edit` and `Delete` apply changes. A preset is complete and in range, or absent. It has its own `PhaseDuration` and `CycleLength`, because domain projects can't share them (ADR-0012).
- **SharedKernel:** `EditTime`, the `updatedAt` value, because every synced module needs it.
- **Domain events:** none. No other module reacts to these changes yet.

### Sounds and appearance

- **The sounds are None, Bell, Chime, Digital and Marimba.** Session Complete defaults to Bell and Break Complete to Chime, both at volume 70. They're only stored for now. PA-191 and PA-192 add the audio and the playback.
- **Appearance defaults to System.**

### Tag presets

- **Nothing is swapped or saved.** The settings in effect are the selected tag's preset if it has one, and the user's own settings otherwise. Deselecting the tag therefore restores them by itself.
- **While a preset is active,** Settings shows its values read-only, says "Preset active" with the tag's name, and links to the tag.
- **The selected tag is local to each client** until Timer Sync shares it (PA-183).
- **A deleted tag counts as no tag,** wherever it's referenced. That's how its Sessions become untagged.
- **No timer vectors:** this is a lookup, not a timer transition, so each client tests it directly.

### Clients

- **Local stores:** IndexedDB on the web, through the small `idb` wrapper, and SwiftData on iPhone. There's one store per account. Signing out keeps it, so edits that haven't been sent yet aren't lost.
- **Sync runs** at start, after an edit, and when the app or tab comes back to the foreground. The web also syncs when the browser comes back online. It pushes pending records, then pulls.
- **A pending record stays pending** if it was edited again while being sent.
- **The web applies the synced appearance with Material UI's `setMode`,** instead of the custom `storageManager` that ADR-0008 planned. Material UI's own `localStorage` copy still prevents a flash at load.
- **The web app requires sign-in,** like the iPhone app (ADR-0015).

## Alternatives Considered

### Alternative 1: Plain online endpoints with a read cache
- **Pros**: much less client code.
- **Cons**: no offline edits, and PA-186 would have to rework the endpoints.
- **Why not**: the owner chose to follow ADR-0001 now.

### Alternative 2: One combined sync endpoint for every record type
- **Pros**: one request per sync, one cursor.
- **Cons**: one command would change several modules' contexts, which don't share a transaction (ADR-0014).
- **Why not**: it breaks the module boundaries to save one small request.

### Alternative 3: Copy the preset into the settings and keep the old values to restore
- **Pros**: matches the spec's wording literally.
- **Cons**: needs a saved copy, which can go stale or sync halfway.
- **Why not**: looking the preset up gives the same behaviour with no extra state.

## Consequences

### Positive
- Threads and Sessions can reuse the protocol, `EditTime` and both clients' stores.
- Settings and tags work offline and never wait for the network.

### Negative
- The merge rules exist in three languages, each with its own tests.
- PR preview environments can't sign in (ADR-0009), so they show only the sign-in screen.
- Two devices that edit different settings while offline keep only the later device's record (ADR-0001's per-record choice).

### Risks
- **A long-running transaction anywhere in the database holds the cursor back.** Clients then receive changes later, but never miss them.
- **Local data stays in the browser after sign-out.** It's only settings and tag names.
