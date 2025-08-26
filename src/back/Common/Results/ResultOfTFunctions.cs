namespace TicTacToe.Back.Common.Results;

public static class ResultOfTFunctions
{
    public static Result<T> Peek<T>(this Result<T> res, Action<T>? onSuccess = null, Action<Exception>? onFail = null)
    {
        if (res.Successful) onSuccess?.Invoke(res.Value);
        else onFail?.Invoke(res.Exception);
        return res;
    }

    public static Result<R> Bind<T, R>(this Result<T> res, Func<T, Result<R>> onSuccess, Func<Exception, Result<R>>? onFail = null)
        => res.Successful ? onSuccess(res.Value) : (onFail?.Invoke(res.Exception) ?? res.Exception);

    public static Result<R> Map<T, R>(this Result<T> res, Func<T, R> onSuccess, Func<Exception, R>? onFail = null)
        => res.Successful ? onSuccess(res.Value) : (onFail is { } ? onFail(res.Exception) : res.Exception);

    public static R Match<T, R>(this Result<T> res, Func<T, R> onSuccess, Func<Exception, R> onFail)
        => res.Successful ? onSuccess(res.Value) : onFail(res.Exception);

    public static T ValueOr<T>(this Result<T> res, T @default) => res.Successful ? res.Value : @default;
    public static T ValueOr<T>(this Result<T> res, Func<T> getter) => res.Successful ? res.Value : getter();
    public static T? ToNullable<T>(this Result<T> res) => res.Successful ? res.Value : default;
}