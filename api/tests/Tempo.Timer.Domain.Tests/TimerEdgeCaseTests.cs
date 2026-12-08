namespace Tempo.Timer.Domain.Tests;

public class TimerEdgeCaseTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 9, 0, 0, TimeSpan.Zero);

    private static TimerSettings Settings(int cycleLength = 4) => new(25, 5, 30, cycleLength, false, false);

    [Fact]
    public void Initial_status_is_a_pending_Session_1() =>
        Assert.Equal(
            new TimerStatus(TimerPhase.Session, TimerState.Pending, 1, 1500, null),
            TimerStatus.Initial(Settings()));

    [Fact]
    public void Skip_during_a_break_moves_to_the_next_pending_Session()
    {
        var shortBreak = new TimerStatus(TimerPhase.ShortBreak, TimerState.Running, 2, 300, Now.AddMinutes(5));

        Assert.Equal(
            new TimerStatus(TimerPhase.Session, TimerState.Pending, 3, 1500, null),
            shortBreak.Skip(Settings(), Now.AddMinutes(1)));
    }

    [Fact]
    public void Previous_at_Session_1_stays_on_Session_1()
    {
        var running = TimerStatus.Initial(Settings()).Start(Settings(), Now);

        Assert.Equal(TimerStatus.Initial(Settings()), running.Previous(Settings(), Now.AddMinutes(10)));
    }

    [Fact]
    public void Cycle_length_1_alternates_Session_and_Long_Break()
    {
        var settings = Settings(cycleLength: 1);
        var session = TimerStatus.Initial(settings);

        var longBreak = session.Next(settings, Now);

        Assert.Equal(new TimerStatus(TimerPhase.LongBreak, TimerState.Pending, 1, 1800, null), longBreak);
        Assert.Equal(session, longBreak.Next(settings, Now));
    }

    [Fact]
    public void Skipping_through_a_cycle_follows_the_phase_order()
    {
        var settings = Settings(cycleLength: 3);
        var status = TimerStatus.Initial(settings);
        var phases = new List<(TimerPhase, int)>();

        for (var step = 0; step < 7; step++)
        {
            phases.Add((status.Phase, status.CycleProgress));
            status = status.Skip(settings, Now);
        }

        Assert.Equal(
            [
                (TimerPhase.Session, 1), (TimerPhase.ShortBreak, 1),
                (TimerPhase.Session, 2), (TimerPhase.ShortBreak, 2),
                (TimerPhase.Session, 3), (TimerPhase.LongBreak, 3),
                (TimerPhase.Session, 1),
            ],
            phases);
    }

    [Theory]
    [InlineData(0, 5, 30, 4)]
    [InlineData(91, 5, 30, 4)]
    [InlineData(25, 0, 30, 4)]
    [InlineData(25, 91, 30, 4)]
    [InlineData(25, 5, 0, 4)]
    [InlineData(25, 5, 91, 4)]
    [InlineData(25, 5, 30, 0)]
    [InlineData(25, 5, 30, 11)]
    public void Settings_out_of_range_are_rejected(int session, int shortBreak, int longBreak, int cycleLength) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new TimerSettings(session, shortBreak, longBreak, cycleLength, false, false));

    [Theory]
    [InlineData(1, 1, 1, 1)]
    [InlineData(90, 90, 90, 10)]
    public void Settings_at_the_limits_are_accepted(int session, int shortBreak, int longBreak, int cycleLength)
    {
        var settings = new TimerSettings(session, shortBreak, longBreak, cycleLength, false, false);

        Assert.Equal(cycleLength, settings.CycleLength);
    }
}
