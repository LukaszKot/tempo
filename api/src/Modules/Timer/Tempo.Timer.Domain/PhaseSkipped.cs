using Tempo.SharedKernel.Domain;

namespace Tempo.Timer.Domain;

public sealed record PhaseSkipped(AccountId AccountId, TimerPhase Phase, int CycleProgress, DateTimeOffset OccurredAt)
    : IDomainEvent;
