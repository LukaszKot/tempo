using Tempo.SharedKernel.Domain.Errors;
using Tempo.SharedKernel.Domain.ValueObjects;

namespace Tempo.SharedKernel.Tests;

public class EditTimeTests
{
    [Fact]
    public void An_edit_time_keeps_its_milliseconds() =>
        Assert.Equal(1_798_329_600_123, EditTime.Create(1_798_329_600_123).Value.UnixMilliseconds);

    [Fact]
    public void A_negative_edit_time_is_not_created() =>
        Assert.Equal(SharedKernelErrors.InvalidEditTime, EditTime.Create(-1).Error);

    [Fact]
    public void Only_an_earlier_edit_time_is_older()
    {
        var earlier = EditTime.Create(1).Value;
        var later = EditTime.Create(2).Value;

        Assert.True(earlier.IsOlderThan(later));
        Assert.False(later.IsOlderThan(earlier));
        Assert.False(later.IsOlderThan(later));
        Assert.True(EditTime.Epoch.IsOlderThan(earlier));
    }
}
