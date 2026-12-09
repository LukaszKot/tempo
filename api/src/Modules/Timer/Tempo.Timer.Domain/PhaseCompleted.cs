using Tempo.SharedKernel;

namespace Tempo.Timer.Domain;

public sealed record PhaseCompleted(AccountId AccountId, TimerPhase Phase, int CycleProgress, DateTimeOffset OccurredAt)
    : IDomainEvent;
