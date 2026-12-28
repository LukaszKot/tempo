using System.Text.Json;
using System.Text.Json.Serialization;

using Tempo.Timer.Domain.Aggregates;
using Tempo.Timer.Domain.ValueObjects;

namespace Tempo.Timer.Domain.Tests;

public class TimerVectorTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    private static readonly Dictionary<string, TimerVector> Vectors = Directory
        .GetFiles(Path.Combine(AppContext.BaseDirectory, "timer-vectors"), "*.json")
        .SelectMany(path => JsonSerializer.Deserialize<TimerVectorFile>(File.ReadAllText(path), JsonOptions)!.Cases
            .Select(vector => (Id: $"{Path.GetFileNameWithoutExtension(path)} / {vector.Name}", Vector: vector)))
        .ToDictionary(entry => entry.Id, entry => entry.Vector);

    public static TheoryData<string> Cases => new(Vectors.Keys.Order());

    [Fact]
    public void Vectors_are_found() => Assert.NotEmpty(Vectors);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Timer_follows_the_vector(string id)
    {
        var (_, settings, given, when, then) = Vectors[id];
        var timer = Given.Timer(Given.Account(), settings.ToSettings(), given.ToStatus());

        Action<LiveTimer> action = when.Action switch
        {
            "start" => t => t.Start(when.At),
            "stop" => t => t.Stop(when.At),
            "skip" => t => t.Skip(when.At),
            "next" => t => t.Next(when.At),
            "previous" => t => t.Previous(when.At),
            "restart" => t => t.RestartCycle(),
            "setDuration" => t => t.SetRemaining(Given.Minutes(when.Minutes!.Value), when.At),
            "changeSettings" => t => t.ChangeSettings(when.Settings!.ToSettings(), when.At),
            "tick" => t => t.AdvanceTo(when.At),
            _ => throw new InvalidOperationException($"Unknown action '{when.Action}'."),
        };
        action(timer);

        Assert.Equal(then.ToStatus(), timer.Status);
    }

    private sealed record TimerVectorFile(string Description, TimerVector[] Cases);

    private sealed record TimerVector(
        string Name,
        SettingsJson Settings,
        StatusJson Given,
        TimerAction When,
        StatusJson Then);

    private sealed record SettingsJson(
        int SessionMinutes,
        int ShortBreakMinutes,
        int LongBreakMinutes,
        int CycleLength,
        bool AutoStartBreaks,
        bool AutoStartSessions)
    {
        public TimerSettings ToSettings() =>
            new(
                Given.Minutes(SessionMinutes),
                Given.Minutes(ShortBreakMinutes),
                Given.Minutes(LongBreakMinutes),
                ValueObjects.CycleLength.Create(CycleLength).Value,
                AutoStartBreaks,
                AutoStartSessions);
    }

    private sealed record StatusJson(
        TimerPhase Phase,
        TimerState State,
        int CycleProgress,
        int RemainingSeconds,
        DateTimeOffset? WillCompleteAt)
    {
        public TimerStatus ToStatus() => Given.Status(Phase, State, CycleProgress, RemainingSeconds, WillCompleteAt);
    }

    private sealed record TimerAction(string Action, DateTimeOffset At, int? Minutes, SettingsJson? Settings);
}
