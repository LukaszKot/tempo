using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tempo.Timer.Domain.Tests;

// Runs the shared vectors in spec/timer-vectors (format: its README.md).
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

        var actual = when.Action switch
        {
            "start" => given.Start(settings, when.At),
            "stop" => given.Stop(settings, when.At),
            "skip" => given.Skip(settings, when.At),
            "next" => given.Next(settings, when.At),
            "previous" => given.Previous(settings, when.At),
            "restart" => given.RestartCycle(settings, when.At),
            "tick" => given.AdvanceTo(settings, when.At),
            _ => throw new InvalidOperationException($"Unknown action '{when.Action}'."),
        };

        Assert.Equal(then, actual);
    }

    private sealed record TimerVectorFile(string Description, TimerVector[] Cases);

    private sealed record TimerVector(
        string Name,
        TimerSettings Settings,
        TimerStatus Given,
        TimerAction When,
        TimerStatus Then);

    private sealed record TimerAction(string Action, DateTimeOffset At);
}
