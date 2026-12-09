using Tempo.SharedKernel;

namespace Tempo.Timer.Domain;

public sealed record CycleCompleted(AccountId AccountId, DateTimeOffset OccurredAt) : IDomainEvent;
