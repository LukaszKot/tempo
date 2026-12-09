using Tempo.SharedKernel.Domain;

namespace Tempo.Timer.Domain;

public sealed record PhaseCompleted(AccountId AccountId, TimerPhase Phase, int CycleProgress, DateTimeOffset OccurredAt)
    : IDomainEvent;
