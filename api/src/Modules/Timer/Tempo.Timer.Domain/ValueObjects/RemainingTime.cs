using Tempo.SharedKernel.Results;
using Tempo.Timer.Domain.Errors;

namespace Tempo.Timer.Domain.ValueObjects;

public sealed record RemainingTime
{
    private RemainingTime(int seconds) => Seconds = seconds;

    public int Seconds { get; }

    public static Result<RemainingTime> Create(int seconds) =>
        seconds >= 1 ? new RemainingTime(seconds) : TimerErrors.RemainingTimeOutOfRange;

    public static RemainingTime Of(PhaseDuration duration) => new(duration.Seconds);

    public static RemainingTime Until(DateTimeOffset willCompleteAt, DateTimeOffset now)
    {
        var seconds = (int)Math.Ceiling((willCompleteAt - now).TotalSeconds);

        return seconds >= 1
            ? new RemainingTime(seconds)
            : throw new InvalidOperationException("A phase that has ended has no remaining time.");
    }
}
