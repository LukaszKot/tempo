using Tempo.Settings.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.ValueObjects;

public sealed record PhaseEndSound
{
    public const int MinVolume = 0;
    public const int MaxVolume = 100;

    public static readonly PhaseEndSound SessionCompleteDefault = new(Sound.Bell, 70);
    public static readonly PhaseEndSound BreakCompleteDefault = new(Sound.Chime, 70);

    private PhaseEndSound(Sound sound, int volume)
    {
        Sound = sound;
        Volume = volume;
    }

    public Sound Sound { get; private init; }

    public int Volume { get; private init; }

    public static Result<PhaseEndSound> Create(Sound sound, int volume) =>
        volume is >= MinVolume and <= MaxVolume ? new PhaseEndSound(sound, volume) : SettingsErrors.VolumeOutOfRange;

    public Result<PhaseEndSound> With(string? sound, int? volume) =>
        Choice.Parse(sound, Sound, SettingsErrors.UnknownSound).OnSuccess(parsed => Create(parsed, volume ?? Volume));
}
