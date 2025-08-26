namespace TicTacToe.Back.Common.Results;

public partial record struct Result
{
    public static Result<T> New<T>(T? value, Func<Exception>? onNull = null) => value is { } || onNull is null ? value : onNull();
    public static Result<T> New<T>(Exception exception) => exception;

    public static Result<T> Try<T>(Func<T?> producer, Func<Exception>? onNull = null)
    {
        try { return New(producer(), onNull); }
        catch (Exception e) { return e; }
    }


    public static async ValueTask<Result<T>> NewAsync<T>(Task<T?> task, Func<Exception>? onNull = null)
    {
        try { return New(await task, onNull); }
        catch (Exception e) { return e; }
    }
    public static async ValueTask<Result<T>> NewAsync<T>(ValueTask<T?> task, Func<Exception>? onNull = null)
    {
        try { return New(await task, onNull); }
        catch (Exception e) { return e; }
    }

    public static async ValueTask<Result<T>> TryAsync<T>(Func<Task<T?>> producer, Func<Exception>? onNull = null)
    {
        try { return New(await producer(), onNull); }
        catch (Exception e) { return e; }
    }
    public static async ValueTask<Result<T>> TryAsync<T>(Func<ValueTask<T?>> producer, Func<Exception>? onNull = null)
    {
        try { return New(await producer(), onNull); }
        catch (Exception e) { return e; }
    }
}

public static class ResultOfTFromExctensions
{
    public static Result<T> ToResult<T>(this T? value, Func<Exception>? onNull = null) => Result.New(value, onNull);
    public static Result<T> ToResult<T>(this Exception exception) => Result.New<T>(exception);

    public static async ValueTask<Result<T>> ToResultAsync<T>(this Task<T?> task, Func<Exception>? onNull = null) => await Result.NewAsync(task, onNull);
    public static async ValueTask<Result<T>> ToResultAsync<T>(this ValueTask<T?> task, Func<Exception>? onNull = null) => await Result.NewAsync(task, onNull);
}