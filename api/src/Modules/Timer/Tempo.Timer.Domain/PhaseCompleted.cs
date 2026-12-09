using Tempo.SharedKernel;

namespace Tempo.Timer.Domain;

// A phase's time ran out. OccurredAt is when it ended (its willCompleteAt), even when noticed later.
public sealed record PhaseCompleted(AccountId AccountId, TimerPhase Phase, int CycleProgress, DateTimeOffset OccurredAt)
    : IDomainEvent;
