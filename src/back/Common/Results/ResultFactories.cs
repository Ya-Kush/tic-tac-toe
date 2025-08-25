namespace TicTacToe.Back.Common.Results;

public partial record struct Result
{
    public static Result New() => true;
    public static Result New(Exception exception) => exception;
    public static Result Try(Action action)
    {
        try { action(); return New(); }
        catch (Exception e) { return e; }
    }
    public async static Task<Result> TryAsync(Func<Task> action)
    {
        try { await action(); return New(); }
        catch (Exception e) { return e; }
    }

    public static Result<T> New<T>(T? value) => value;
    public static Result<T> New<T>(Exception exception) => exception;
    public static Result<T> Try<T>(Func<T> producer)
    {
        try { return producer(); }
        catch (Exception e) { return e; }
    }
    public async static Task<Result<T>> TryAsync<T>(Func<Task<T>> producer)
    {
        try { return await producer(); }
        catch (Exception e) { return e; }
    }
}

public static class ResultFromExtensions
{
    public static Result ToResult(this Exception exception) => exception;
    public static Result<T> ToResult<T>(this Exception exception) => exception;
    public static Result<T> ToResult<T>(this T? value) => value;
}