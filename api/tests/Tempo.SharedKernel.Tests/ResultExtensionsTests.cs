using Tempo.SharedKernel.Results;

namespace Tempo.SharedKernel.Tests;

public class ResultExtensionsTests
{
    private static readonly Error Failure = new("test.failure", "Something failed.");

    [Fact]
    public void An_action_gets_the_value_and_keeps_the_result()
    {
        Result<int> success = 42;
        var seen = 0;

        var result = success.OnSuccess(value => { seen = value; });

        Assert.Equal(42, seen);
        Assert.Same(success, result);
    }

    [Fact]
    public void A_mapped_value_becomes_the_result()
    {
        Result<int> success = 42;
        Result<int> failure = Failure;

        Assert.Equal("#42", success.OnSuccess(value => $"#{value}").Value);
        Assert.Equal(Failure, failure.OnSuccess(value => $"#{value}").Error);
    }

    [Fact]
    public void A_next_step_replaces_the_result()
    {
        Result<int> success = 42;

        Assert.Equal("#42", success.OnSuccess(value => ToText(value)).Value);
        Assert.Equal(Failure, success.OnSuccess(_ => Fail()).Error);
    }

    [Fact]
    public void A_failure_skips_every_later_step()
    {
        Result<int> failure = Failure;
        var calls = 0;

        var result = failure
            .OnSuccess(_ => { calls++; })
            .OnSuccess(value =>
            {
                calls++;
                return ToText(value);
            });

        Assert.Equal(0, calls);
        Assert.Equal(Failure, result.Error);
    }

    private static Result<string> ToText(int value) => $"#{value}";

    private static Result<string> Fail() => Failure;
}
