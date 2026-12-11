using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Events;

public sealed record PhaseCompleted(AccountId AccountId, TimerPhase Phase, CycleProgress CycleProgress, DateTimeOffset OccurredAt)
    : IDomainEvent;
