# ADR-0017: Editing a live timer, and where the web app keeps it

**Date**: 2026-12-28
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-181

## Context

ADR-0004 fixed the timer rules but left two of them to later tickets: editing the current phase's duration, and what a live timer does when its settings change. PA-181 builds the web Timer page and needs both. ADR-0001 requires a rule to be the same in every client, so they're decided here and added to the shared vectors.

The page also has to keep the timer across reloads and closed tabs. ADR-0001 puts web data in IndexedDB.

## Decision

### Editing the current phase's duration

- **`setDuration` sets the time left** to 1 to 90 whole minutes, in any state. A pending or paused phase keeps its state. A running phase keeps running, with `willCompleteAt = at + minutes`.
- **It's a one-off.** The settings don't change, and the next phase of that kind uses them again.

### Changing the settings of a live timer

`changeSettings` replaces the effective settings: the user's own, or the selected tag's preset (ADR-0016).

- **A pending phase takes its new duration at once,** but only if that phase's configured duration changed. Any other change keeps a one-off edit.
- **A running or paused phase keeps its time.** New durations apply from the next phase.
- **Auto-start applies at once.**
- **A new cycle length N applies at once.** A Session or Short Break n becomes `min(n, N)`. A Long Break becomes N, which keeps ADR-0004's rule that a Long Break has n = N.
- **After Short Break n comes Session `min(n + 1, N)`.** Without the cap, shortening the cycle during a break could lead to a Session beyond its end. The user still reaches a Long Break.

Both actions first apply any phase ends up to their time, with the old settings, like every other action.

### Domain model

- **Aggregate:** `LiveTimer` gains the commands `SetRemaining(PhaseDuration, now)` and `ChangeSettings(TimerSettings, now)`. They take valid value objects, so they can't fail (ADR-0006).
- **Value object:** `CycleProgress` gains `CappedAt(CycleLength)` and `LastOf(CycleLength)`.
- **Invariants:** unchanged. `ChangeSettings` keeps `cycleProgress` within the new cycle length.
- **Domain events:** none new.

### Session title

The title stays until the user changes it, like the selected tag. An empty title becomes "Session". Breaks show no title.

### The web app's live timer

- **Storage:** one `localStorage` record per account, holding the settings the timer runs with, its status and the title. This is an exception to ADR-0001's IndexedDB; settings and tags stay there.
- **Several tabs:** each action reads the record again before changing it, and the browser's `storage` event updates the other tabs.
- **Catch-up:** the timer is brought up to the current time when the app opens, once a second while running, and when the tab becomes visible.
- **Keyboard:** Space starts and stops the timer on the Timer page only. In a text field, in a dialog or on a focused control, Space keeps its normal meaning. S opens Settings from any page, except in a text field, a dialog or an open menu.
  - *Amended 2026-12-28 (PA-552):* this was ⌘, (or Ctrl+,), but it didn't work in Chrome or Safari. The owner chose S.

## Alternatives Considered

### Alternative 1: Clicking the countdown edits the setting
- **Pros**: one duration to think about; no one-off state.
- **Cons**: changes every later phase, and can't work while a tag preset is active.
- **Why not**: the spec says "change the current phase", and the owner chose the one-off.

### Alternative 2: The edited duration counts the time already spent
- **Pros**: matches the word "duration".
- **Cons**: the status needs a planned-length field in every client and vector.
- **Why not**: the owner chose the simpler time left.

### Alternative 3: Changed settings wait for the next phase or cycle
- **Pros**: the current phase never changes by itself.
- **Cons**: picking a tag with a preset just before Start wouldn't affect that Session.
- **Why not**: the owner chose to update a pending phase.

### Alternative 4: Keep the live timer in IndexedDB
- **Pros**: one kind of storage.
- **Cons**: writes are asynchronous, so a reload right after a click can lose it; other tabs need a separate `BroadcastChannel`; a new object store needs a version upgrade, which a tab running an older build blocks.
- **Why not**: the timer is one small record that has to be saved at once.

## Consequences

### Positive
- PA-182 gets both rules as vectors, and PA-183 can send both actions to the server.
- The timer survives a reload or a closed tab, and open tabs agree.

### Negative
- Web data lives in two kinds of storage.
- A Session's planned length can't be read from the status after an edit. PA-186, which records it, has to decide how to track it.

### Risks
- **A single-letter shortcut can be pressed by accident.** It only changes the page, and the timer keeps running.
