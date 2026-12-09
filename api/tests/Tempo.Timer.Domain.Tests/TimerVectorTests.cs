using System.Text.Json;
using System.Text.Json.Serialization;

using Tempo.SharedKernel;

namespace Tempo.Timer.Domain.Tests;

// Runs the shared vectors in spec/timer-vectors (format: its README.md) through the LiveTimer aggregate.
public class TimerVectorTests
{
    private static readonly AccountId Account = new(Guid.Parse("7c9e6679-7425-40de-944b-e07fc1f90ae7"));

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
        var timer = LiveTimer.Restore(Account, settings, given.ToStatus());

        Action<LiveTimer> action = when.Action switch
        {
            "start" => t => t.Start(when.At),
            "stop" => t => t.Stop(when.At),
            "skip" => t => t.Skip(when.At),
            "next" => t => t.Next(when.At),
            "previous" => t => t.Previous(when.At),
            "restart" => t => t.RestartCycle(),
            "tick" => t => t.AdvanceTo(when.At),
            _ => throw new InvalidOperationException($"Unknown action '{when.Action}'."),
        };
        action(timer);

        Assert.Equal(then.ToStatus(), timer.Status);
    }

    private sealed record TimerVectorFile(string Description, TimerVector[] Cases);

    private sealed record TimerVector(
        string Name,
        TimerSettings Settings,
        StatusJson Given,
        TimerAction When,
        StatusJson Then);

    private sealed record StatusJson(
        TimerPhase Phase,
        TimerState State,
        int CycleProgress,
        int RemainingSeconds,
        DateTimeOffset? WillCompleteAt)
    {
        public TimerStatus ToStatus() =>
            TimerStatus.Create(Phase, State, CycleProgress, RemainingSeconds, WillCompleteAt);
    }

    private sealed record TimerAction(string Action, DateTimeOffset At);
}
