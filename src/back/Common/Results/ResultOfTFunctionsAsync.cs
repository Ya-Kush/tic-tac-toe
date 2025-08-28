namespace TicTacToe.Back.Common.Results;

public static class ResultOfTFunctionsAsync
{
    public static async ValueTask<Result<T>> PeekAsync<T>(this ValueTask<Result<T>> resTask, Func<T, ValueTask>? onSuccess = null, Func<Exception, ValueTask>? onFail = null) => await (await resTask).PeekAsync(onSuccess, onFail);
    public static async ValueTask<Result<T>> PeekAsync<T>(this ValueTask<Result<T>> resTask, Action<T>? onSuccess = null, Action<Exception>? onFail = null) => (await resTask).Peek(onSuccess, onFail);
    public static async ValueTask<Result<T>> PeekAsync<T>(this Result<T> res, Func<T, ValueTask>? onSuccess = null, Func<Exception, ValueTask>? onFail = null)
    #warning CA2012
    { await (res.Successful ? onSuccess?.Invoke(res.Value) : onFail?.Invoke(res.Exception) ?? ValueTask.CompletedTask)!.Value; return res; }

    public static async ValueTask<Result<R>> BindAsync<T, R>(this ValueTask<Result<T>> resTask, Func<T, ValueTask<Result<R>>> onSuccess, Func<Exception, ValueTask<Result<R>>>? onFail = null) => await (await resTask).BindAsync(onSuccess, onFail);
    public static async ValueTask<Result<R>> BindAsync<T, R>(this ValueTask<Result<T>> resTask, Func<T, Result<R>> onSuccess, Func<Exception, Result<R>>? onFail = null) => (await resTask).Bind(onSuccess, onFail);
    public static async ValueTask<Result<R>> BindAsync<T, R>(this Result<T> res, Func<T, ValueTask<Result<R>>> onSuccess, Func<Exception, ValueTask<Result<R>>>? onFail = null)
        => res.Successful ? await onSuccess(res.Value) : (onFail is { } ? await onFail(res.Exception) : res.Exception);

    public static async ValueTask<Result<R>> MapAsync<T, R>(this ValueTask<Result<T>> resTask, Func<T, ValueTask<R>> onSuccess, Func<Exception, ValueTask<R>>? onFail = null) => await (await resTask).MapAsync(onSuccess, onFail);
    public static async ValueTask<Result<R>> MapAsync<T, R>(this ValueTask<Result<T>> resTask, Func<T, R> onSuccess, Func<Exception, R>? onFail = null) => (await resTask).Map(onSuccess, onFail);
    public static async ValueTask<Result<R>> MapAsync<T, R>(this Result<T> res, Func<T, ValueTask<R>> onSuccess, Func<Exception, ValueTask<R>>? onFail = null)
        => res.Successful ? await onSuccess(res.Value) : (onFail is { } ? await onFail(res.Exception) : res.Exception);

    public static async ValueTask<R> MatchAsync<T, R>(this ValueTask<Result<T>> res, Func<T, ValueTask<R>> onSuccess, Func<Exception, ValueTask<R>> onFail) => await (await res).MatchAsync(onSuccess, onFail);
    public static async ValueTask<R> MatchAsync<T, R>(this ValueTask<Result<T>> resTask, Func<T, R> onSuccess, Func<Exception, R> onFail) => (await resTask).Match(onSuccess, onFail);
    public static async ValueTask<R> MatchAsync<T, R>(this Result<T> res, Func<T, ValueTask<R>> onSuccess, Func<Exception, ValueTask<R>> onFail)
        => await (res.Successful ? onSuccess(res.Value) : onFail(res.Exception));

    public static async ValueTask<T> ValueOrAsync<T>(this ValueTask<Result<T>> resTask, Func<Task<T>> getter) => (await resTask).ValueOr(await getter());
    public static async ValueTask<T> ValueOrAsync<T>(this ValueTask<Result<T>> resTask, Func<T> getter) => (await resTask).ValueOr(getter);
    public static async ValueTask<T> ValueOrAsync<T>(this ValueTask<Result<T>> resTask, T @default) => (await resTask).ValueOr(@default);
    public static async ValueTask<T?> ToNullableAsync<T>(this ValueTask<Result<T>> resTask) => (await resTask).ToNullable();

    public static ValueTask<T> AsValueTask<T>(this Task<T> task) => new(task);
}