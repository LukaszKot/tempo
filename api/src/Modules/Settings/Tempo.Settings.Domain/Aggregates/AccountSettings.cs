using Tempo.Settings.Domain.ValueObjects;
using Tempo.SharedKernel.Domain;
using Tempo.SharedKernel.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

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

    public static Result<AccountSettings> Create(
        AccountId accountId,
        int sessionMinutes,
        int shortBreakMinutes,
        int longBreakMinutes,
        int cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions,
        bool timerSync,
        bool progressiveCycle) =>
        PhaseDuration.Create(sessionMinutes).OnSuccess(session =>
            PhaseDuration.Create(shortBreakMinutes).OnSuccess(shortBreak =>
                PhaseDuration.Create(longBreakMinutes).OnSuccess(longBreak =>
                    CycleLength.Create(cycleLength).OnSuccess(cycle =>
                        new AccountSettings(
                            accountId,
                            session,
                            shortBreak,
                            longBreak,
                            cycle,
                            autoStartBreaks,
                            autoStartSessions,
                            timerSync,
                            progressiveCycle)))));

    public static Result<AccountSettings> CreateDefault(AccountId accountId) => Create(
        accountId,
        sessionMinutes: 25,
        shortBreakMinutes: 5,
        longBreakMinutes: 30,
        cycleLength: 4,
        autoStartBreaks: false,
        autoStartSessions: false,
        timerSync: false,
        progressiveCycle: false);
}
