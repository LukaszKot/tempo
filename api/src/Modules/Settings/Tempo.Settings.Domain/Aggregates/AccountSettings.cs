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

    public PhaseEndSound SessionCompleteSound { get; private set; } = PhaseEndSound.SessionCompleteDefault;

    public PhaseEndSound BreakCompleteSound { get; private set; } = PhaseEndSound.BreakCompleteDefault;

    public Appearance Appearance { get; private set; } = Appearance.System;

    public EditTime UpdatedAt { get; private set; } = EditTime.Epoch;

    public static Result<AccountSettings> Create(
        AccountId accountId,
        int sessionMinutes,
        int shortBreakMinutes,
        int longBreakMinutes,
        int cycleLength,
        bool autoStartBreaks,
        bool autoStartSessions,
        bool timerSync,
        bool progressiveCycle)
    {
        var session = PhaseDuration.Create(sessionMinutes);
        var shortBreak = PhaseDuration.Create(shortBreakMinutes);
        var longBreak = PhaseDuration.Create(longBreakMinutes);
        var cycle = CycleLength.Create(cycleLength);

        return Result.Combine(session, shortBreak, longBreak, cycle)
            .OnSuccess(() => new AccountSettings(
                accountId,
                session.Value,
                shortBreak.Value,
                longBreak.Value,
                cycle.Value,
                autoStartBreaks,
                autoStartSessions,
                timerSync,
                progressiveCycle));
    }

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

    public Result Change(SettingsEdit edit, EditTime editedAt) => Result.Success();
}
