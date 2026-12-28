# Timer test vectors

Language-neutral cases for the timer rules (ADR-0001, ADR-0004, ADR-0017). The .NET domain (`api/src/Modules/Timer/Tempo.Timer.Domain.Tests`) runs every case, and the web and iPhone clients run the same files. A rule change updates the vectors and all three implementations in the same PR.

Each `*.json` file holds one topic:

```json
{
  "description": "What the cases in this file cover.",
  "cases": [
    {
      "name": "stop a running Session keeps the remaining time",
      "settings": { "sessionMinutes": 25, "shortBreakMinutes": 5, "longBreakMinutes": 30,
                    "cycleLength": 4, "autoStartBreaks": false, "autoStartSessions": false },
      "given": { "phase": "session", "state": "running", "cycleProgress": 1,
                 "remainingSeconds": 1500, "willCompleteAt": "2026-01-01T09:25:00Z" },
      "when":  { "action": "stop", "at": "2026-01-01T09:10:00Z" },
      "then":  { "phase": "session", "state": "paused", "cycleProgress": 1,
                 "remainingSeconds": 900, "willCompleteAt": null }
    }
  ]
}
```

- **`settings`**: durations in minutes (1 to 90), `cycleLength` 1 to 10, and the two auto-start toggles.
- **`given` / `then`**: the TimerStatus fields from the spec's data model. `phase` is `session`, `shortBreak` or `longBreak`; `state` is `pending`, `running` or `paused`. `cycleProgress` is the current Session number n (a break carries the n of the Session before it). `willCompleteAt` is an ISO 8601 instant while running and `null` otherwise.
- **`when.action`**: `start`, `stop`, `skip`, `next`, `previous`, `restart`, `setDuration`, `changeSettings` or `tick`. `tick` only observes the timer.
- **`when.minutes`**: only for `setDuration`. The time left to set, 1 to 90 minutes (ADR-0017).
- **`when.settings`**: only for `changeSettings`. The complete new settings, in the same format as `settings` (ADR-0017).
- **`when.at`**: the wall-clock time of the action. Every action first applies any phase ends up to `at` (see Catch-up in ADR-0004), then acts.

A runner applies the action to `given` with `settings` at `at` and compares the result with `then`, field by field. `then.remainingSeconds` is the remaining time at `at`, rounded up to a whole second.
