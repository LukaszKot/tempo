namespace Tempo.SharedKernel;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
