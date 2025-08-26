namespace TicTacToe.Back.Common.Results;

public partial record struct Result
{
    public static Result New() => true;
    public static Result New(Exception exception) => exception;

    public static Result Try(Action action)
    {
        try { action(); return true; }
        catch (Exception e) { return e; }
    }


    public static async ValueTask<Result> NewAsync(Task task)
    {
        try { await task; return true; }
        catch (Exception e) { return e; }
    }
    public static async ValueTask<Result> NewAsync(ValueTask task)
    {
        try { await task; return true; }
        catch (Exception e) { return e; }
    }

    public static async ValueTask<Result> TryAsync(Func<Task> action)
    {
        try { await action(); return true; }
        catch (Exception e) { return e; }
    }
    public static async ValueTask<Result> TryAsync(Func<ValueTask> action)
    {
        try { await action(); return true; }
        catch (Exception e) { return e; }
    }
}

public static class ResultFromExtensions
{
    public static Result ToResult(this Exception exception) => exception;

    public static async ValueTask<Result> ToResultAsync(this Task task) => await Result.NewAsync(task);
    public static async ValueTask<Result> ToResultAsync(this ValueTask task) => await Result.NewAsync(task);
}