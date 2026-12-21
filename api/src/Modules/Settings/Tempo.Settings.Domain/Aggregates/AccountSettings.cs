using Tempo.Settings.Domain.ValueObjects;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.Settings.Domain.Aggregates;

public sealed class AccountSettings : AggregateRoot<AccountId>
{
    private AccountSettings(
        AccountId id,
        PhaseDuration sessionDuration,
        PhaseDuration shortBreakDuration,
        PhaseDuration longBreakDuration,
        CycleLength cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions,
        bool timerSync,
        bool progressiveCycle)
        : base(id)
    {
        SessionDuration = sessionDuration;
        ShortBreakDuration = shortBreakDuration;
        LongBreakDuration = longBreakDuration;
        CycleLength = cycleLength;
        AutoStartBreaks = autoStartBreaks;
        AutoStartSessions = autoStartSessions;
        TimerSync = timerSync;
        ProgressiveCycle = progressiveCycle;
    }

    public PhaseDuration SessionDuration { get; private set; }

    public PhaseDuration ShortBreakDuration { get; private set; }

    public PhaseDuration LongBreakDuration { get; private set; }

    public CycleLength CycleLength { get; private set; }

    public bool AutoStartBreaks { get; private set; }

    public bool AutoStartSessions { get; private set; }

    public bool TimerSync { get; private set; }

    public bool ProgressiveCycle { get; private set; }

    public static AccountSettings CreateDefault(AccountId accountId) => throw new NotImplementedException();
}
