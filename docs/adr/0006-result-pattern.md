# ADR-0006: Errors are Result values, not exceptions

**Date**: 2026-12-09
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-179

## Context

The first Timer domain (PA-179) threw `ArgumentException`s when an invariant was violated: settings out of range, an inconsistent `TimerStatus`, an empty account id. Those are expected outcomes, not bugs. A user can type a 95-minute Session, and a stored or synced status can be inconsistent. If they are exceptions, every caller needs `try`/`catch`, and nothing in a method's signature says it can fail. The owner chose the Result pattern for the Domain and Application layers, with Tempo's own type rather than a library (2026-12-09).

## Decision

- **`Tempo.SharedKernel` has the Result types** in its `Results` folder (namespace `Tempo.SharedKernel.Results`):
  - `Error(Code, Message)`: a record. `Code` is stable and dotted (e.g. `timer.settings.sessionMinutes`) so that APIs and clients can match on it. `Message` is for people.
  - `Result`: success, or failure with one `Error`.
  - `Result<T>`: success with a `Value`, or failure with one `Error`.
  - Reading `Value` from a failure, or `Error` from a success, throws `InvalidOperationException`. That is a bug in the caller.
- **The Domain returns Results.**
  - An object that can't be built from every input has a private constructor and a `Create` factory that returns `Result<T>`.
  - A method that can fail returns `Result` or `Result<T>`.
  - A method that can't fail returns plain values.
  - Each module keeps its errors in one static class (e.g. `TimerErrors`). The SharedKernel keeps its own in `SharedKernelErrors`.
- **The Application layer returns Results.** Handlers pass domain failures on and add their own (e.g. "not found"). The API host maps them to HTTP problem details. That mapping is built by the first endpoint ticket.
- **Exceptions are only for bugs and infrastructure faults:** a misused Result, a database outage, a cancelled request.
- **No-op commands succeed.** A Timer command that doesn't fit the current state (e.g. Start while Running) leaves the status unchanged and isn't an error (ADR-0004). Timer Sync and Shortcuts stay idempotent.

In the Timer module:
- `AccountId.Create`, `TimerSettings.Create`, `TimerStatus.Create` and `LiveTimer.Restore` return `Result<T>`.
- `LiveTimer.Create` and the timer commands can't fail, so they return plain values.
- The aggregate builds the statuses it computes through internal factories, without a Result. Their inputs are already valid by construction.

## Alternatives Considered

### Alternative 1: Exceptions for invariant violations
- **Pros**: Idiomatic .NET; no wrapper type.
- **Cons**: Failure is invisible in signatures; callers need `try`/`catch` for expected outcomes; exceptions are costly as control flow.
- **Why not**: The owner chose the Result pattern.

### Alternative 2: A library (ErrorOr, FluentResults)
- **Pros**: Ready-made, with more features: multiple errors, error kinds, chaining.
- **Cons**: An external dependency for about 60 lines, plus its API conventions.
- **Why not**: The owner chose Tempo's own type.

### Alternative 3: Results in the Application layer only
- **Pros**: Smaller change; the Domain keeps throwing on invariant violations.
- **Cons**: The Application layer must validate every input before calling the domain, which duplicates the invariants.
- **Why not**: The owner chose Domain + Application.

## Consequences

### Positive
- Signatures show which operations can fail, and callers must handle the failure.
- Invariants stay in the Domain, with no duplicated checks.
- Stable error codes give the API and clients something to match on.

### Negative
- Callers unwrap Results, which takes more code than letting an exception escape.
- One error per Result. Reporting several validation errors at once would need an extension.

### Risks
- Code might read `Value` without checking for success. Mitigation: tests cover the failure paths, and doing so throws loudly instead of continuing with bad data.
