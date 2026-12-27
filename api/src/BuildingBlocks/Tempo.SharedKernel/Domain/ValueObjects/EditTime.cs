using Tempo.SharedKernel.Domain.Errors;
using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Domain.ValueObjects;

public sealed record EditTime
{
    public static readonly EditTime Epoch = new(0);

    private EditTime(long unixMilliseconds) => UnixMilliseconds = unixMilliseconds;

    public long UnixMilliseconds { get; }

    public static Result<EditTime> Create(long unixMilliseconds) =>
        unixMilliseconds >= 0 ? new EditTime(unixMilliseconds) : SharedKernelErrors.InvalidEditTime;

    public bool IsOlderThan(EditTime other) => UnixMilliseconds < other.UnixMilliseconds;
}
