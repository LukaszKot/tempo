# ADR-0004: Timer state model and the timer test-vector format

**Date**: 2026-12-08
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-179

## Context

ADR-0001 makes the .NET domain the reference implementation of the timer rules and keeps the TypeScript and Swift clients in agreement through a shared JSON test-vector suite. PA-179 builds the suite and the .NET implementation for the core timer: phases, states, controls, auto-start and wall-clock remaining time.

The spec (`docs/design-spec.md`, Interaction rules and its timer diagram) settles most transitions but leaves four gaps: what Previous does at Session 1, what follows a skipped Session, how a running timer catches up after sleep with auto-start on, and what `cycleProgress` counts. Because the vectors become the contract for all three clients, these answers have to be fixed before either client implements them.

## Decision

### State

The timer status is `phase` (`session`, `shortBreak`, `longBreak`), `state` (`pending`, `running`, `paused`), `cycleProgress`, `remainingSeconds` and `willCompleteAt` (set only while running). The settings it depends on are the three durations in minutes (1 to 90), `cycleLength` (1 to 10), `autoStartBreaks` and `autoStartSessions`.

- **`cycleProgress`** is the current Session number n, from 1 to N, where N is the cycle length. A break carries the n of the Session before it, so a Long Break always has n = N.
- **Time** is whole seconds. While running, `willCompleteAt` is the truth, and the remaining time at a moment `now` is `willCompleteAt − now`, rounded up.

### Phase order

After Session n comes a Long Break if n = N, otherwise a Short Break. After a Short Break comes Session n + 1, and after a Long Break comes Session 1. With a cycle length of 1, every Session is followed by a Long Break.

### Actions

| Action | Effect |
| --- | --- |
| Start | Pending or Paused → Running, with `willCompleteAt = now + remaining`. |
| Stop | Running → Paused, keeping the remaining time. |
| Time up | The next phase starts Running if its auto-start toggle is on (`autoStartBreaks` for breaks, `autoStartSessions` for Sessions); otherwise it waits Pending at full duration. |
| Skip | From any state, moves to the next phase as if time were up. A skipped Session still counts toward the cycle; marking it incomplete in stats belongs to the Sessions module. |
| Next / Previous | From any state, moves one phase along the cycle and leaves it Pending at full duration. Previous at Session 1 stays on Session 1. |
| Restart cycle | Session 1, Pending, full duration. |

- **Catch-up:** when time is up for a phase and the next phase auto-starts, that phase starts at the previous phase's `willCompleteAt`, not at the moment the client notices. This repeats through every expired phase, so a device that slept through several phases shows exactly what it would have shown awake. It stops at the first phase that is left Pending or hasn't expired yet.
- **Actions happen at a time:** every action first applies the phase ends up to its time, then acts. A Stop that arrives after a Session has ended applies to the break that followed it.
- **No-ops:** Start while Running, and Stop while Pending or Paused, return the status unchanged. A duplicate Shortcuts action or sync message is then harmless.

Out of scope here, each with its own ticket: title, tag, presets, threads, interruptions, progressive cycle and editing the current phase's duration.

### Test vectors

The vectors live in `spec/timer-vectors/`, one JSON file per topic, in the format described in its `README.md`. Each case gives the settings, a `given` status, one action with the time it happens (`at`), and the `then` status. A `tick` action observes the timer at `at`, applying any time-up transitions and reporting the remaining time. Field names and values match TimerStatus in the spec's data model. The .NET tests in `api/tests/Tempo.Timer.Domain.Tests` run every case; the web and iPhone clients will run the same files.

## Alternatives Considered

### Alternative 1: Previous at Session 1 wraps to the previous cycle's Long Break
- **Pros**: Previous is the exact inverse of Next.
- **Cons**: Moving back past the start of the cycle is surprising, and it changes `cycleProgress` from 1 to N.
- **Why not**: The owner chose to stay on Session 1.

### Alternative 2: A skipped Session doesn't count toward the cycle
- **Pros**: The Long Break comes only after N Sessions that ran to completion.
- **Cons**: Skip during a Session would behave differently from time up, and the cycle dots would no longer match the phase order.
- **Why not**: The owner chose to count it. Stats already mark it incomplete.

### Alternative 3: Catch-up stops at the first phase end
- **Pros**: Simpler; only one transition per observation.
- **Cons**: With auto-start on, the next phase starts when the client notices, so the timer drifts away from wall-clock time after sleep or a background tab.
- **Why not**: The spec requires the timer to stay correct after sleep.

### Alternative 4: `cycleProgress` counts completed Sessions (0 to N)
- **Pros**: Maps directly onto filled cycle dots.
- **Cons**: Doesn't match the diagram's n, and a Pending Session 1 and a Session 1 in progress look the same.
- **Why not**: The owner chose the Session number.

## Consequences

### Positive
- The four gaps are fixed in one place, before the web (PA-181) and iPhone (PA-182) timers implement them.
- The domain has no clock and no I/O: every method takes `now`, so the vectors are deterministic.
- No-op actions keep Shortcuts and Timer Sync idempotent.

### Negative
- Each rule lives in three implementations plus its vectors (as ADR-0001 accepts).

### Risks
- The spec Claude Doc doesn't list these four decisions yet. Mitigation: add them to its Interaction rules and re-export `docs/design-spec.md`.
