namespace Tempo.SharedKernel.Results;

public static class ResultExtensions
{
    public static Result OnSuccess(this Result result, Action action)
    {
        if (result.IsSuccess)
        {
            action();
        }

        return result;
    }

    public static Result<TOut> OnSuccess<TOut>(this Result result, Func<TOut> map) =>
        result.IsSuccess ? map() : result.Error;

    public static async Task<Result> OnSuccess(this Result result, Func<Task<Result>> next) =>
        result.IsSuccess ? await next() : result;

    public static Result<T> OnSuccess<T>(this Result<T> result, Action<T> action)
    {
        if (result.IsSuccess)
        {
            action(result.Value);
        }

        return result;
    }

    public static Result<TOut> OnSuccess<T, TOut>(this Result<T> result, Func<T, TOut> map) =>
        result.IsSuccess ? map(result.Value) : result.Error;

    public static Result<TOut> OnSuccess<T, TOut>(this Result<T> result, Func<T, Result<TOut>> next) =>
        result.IsSuccess ? next(result.Value) : result.Error;
}
