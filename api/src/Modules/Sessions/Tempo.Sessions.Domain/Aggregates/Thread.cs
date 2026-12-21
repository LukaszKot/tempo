using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Sessions.Domain.Aggregates;

public sealed class Thread : AggregateRoot<ThreadId>
{
    private Thread(ThreadId id, AccountId accountId, ThreadPosition position, string? name, bool isArchived)
        : base(id)
    {
        AccountId = accountId;
        Position = position;
        Name = name;
        IsArchived = isArchived;
    }

    public AccountId AccountId { get; private set; }

    public ThreadPosition Position { get; private set; }

    public string? Name { get; private set; }

    public bool IsArchived { get; private set; }

    public static Thread Default(AccountId accountId) =>
        new(ThreadId.New(), accountId, ThreadPosition.Create(ThreadPosition.Min).Value, name: null, isArchived: false);
}
