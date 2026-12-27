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

    [Fact]
    public void Combined_successes_run_the_next_step()
    {
        Result<int> number = 42;
        Result<string> text = "tags";
        var calls = 0;

        var combined = Result.Combine(number, text);

        Assert.Equal("42 tags", combined.OnSuccess(() => $"{number.Value} {text.Value}").Value);
        Assert.True(combined.OnSuccess(() => { calls++; }).IsSuccess);
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task An_asynchronous_step_runs_only_after_a_success()
    {
        var calls = 0;

        async Task<Result> FailLater()
        {
            await Task.Yield();
            calls++;
            return Result.Failure(Failure);
        }

        var ran = await Result.Success().OnSuccess(FailLater);
        Assert.Equal(Failure, ran.Error);
        Assert.Equal(1, calls);

        var earlier = new Error("test.earlier", "Failed before.");
        var skipped = await Result.Failure(earlier).OnSuccess(FailLater);
        Assert.Equal(earlier, skipped.Error);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void A_combined_failure_skips_the_next_step()
    {
        Result<int> number = 42;
        var calls = 0;

        var combined = Result.Combine(number, Fail());

        Assert.Equal(Failure, combined.OnSuccess(() => { calls++; }).Error);
        Assert.Equal(Failure, combined.OnSuccess(() => ++calls).Error);
        Assert.Equal(0, calls);
    }

    [Fact]
    public void Combined_failures_keep_the_first_code_and_every_distinct_message()
    {
        var other = new Error("test.other", "Something else failed.");

        var combined = Result.Combine(Fail(), Result.Failure(other), Fail());

        Assert.Equal(new Error("test.failure", "Something failed. Something else failed."), combined.Error);
    }

    private static Result<string> ToText(int value) => $"#{value}";

    private static Result<string> Fail() => Failure;
}
