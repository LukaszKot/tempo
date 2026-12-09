using Tempo.SharedKernel;

namespace Tempo.Timer.Domain;

// The live timer of one account: the aggregate root for every timer command (ADR-0004).
public sealed class LiveTimer : AggregateRoot<AccountId>
{
    private LiveTimer(AccountId id, TimerSettings settings, TimerStatus status)
        : base(id)
    {
        Settings = settings;
        Status = status;
    }

    public TimerSettings Settings { get; }

    public TimerStatus Status { get; private set; }

    public static LiveTimer Create(AccountId id, TimerSettings settings) => throw new NotImplementedException();

    public static LiveTimer Restore(AccountId id, TimerSettings settings, TimerStatus status) =>
        new(id, settings, status);

    public void Start(DateTimeOffset now) => throw new NotImplementedException();

    public void Stop(DateTimeOffset now) => throw new NotImplementedException();

    public void Skip(DateTimeOffset now) => throw new NotImplementedException();

    public void Next(DateTimeOffset now) => throw new NotImplementedException();

    public void Previous(DateTimeOffset now) => throw new NotImplementedException();

    public void RestartCycle() => throw new NotImplementedException();

    public void AdvanceTo(DateTimeOffset now) => throw new NotImplementedException();
}
