using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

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

    public static Result<Thread> Create(AccountId accountId, int position, string? name) =>
        ThreadPosition.Create(position).OnSuccess(threadPosition =>
            new Thread(ThreadId.New(), accountId, threadPosition, name, isArchived: false));

    public static Result<Thread> Default(AccountId accountId) => Create(accountId, ThreadPosition.Min, name: null);
}
