using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Events;

public sealed record CycleCompleted(AccountId AccountId, DateTimeOffset OccurredAt) : IDomainEvent;
