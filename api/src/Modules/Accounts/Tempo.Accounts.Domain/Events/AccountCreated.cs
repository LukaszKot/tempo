using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Accounts.Domain.Events;

public sealed record AccountCreated(AccountId AccountId, DateTimeOffset OccurredAt) : IDomainEvent;
