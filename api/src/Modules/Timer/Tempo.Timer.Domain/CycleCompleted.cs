using Tempo.SharedKernel;

namespace Tempo.Timer.Domain;

// A Long Break ended, was skipped, or was left with Next. Restart cycle doesn't count.
public sealed record CycleCompleted(AccountId AccountId, DateTimeOffset OccurredAt) : IDomainEvent;
