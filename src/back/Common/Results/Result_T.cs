using TicTacToe.Back.Common.Exceptions;

namespace TicTacToe.Back.Common.Results;

public readonly record struct Result<T>
{
    readonly T? _value;
    readonly Func<Exception>? _exceptor;

    public T Value => Successful ? _value! : throw Exception;
    public Exception Exception => Failure ? _exceptor!() : throw new InvalidOperationException();
    public bool Successful => _exceptor is null;
    public bool Failure => _exceptor is { };

    public Result() => _exceptor = () => new UninitailizedException();
    Result(T? value, Exception? exception = null) => (_value, _exceptor)
        = (value, exception) is (null, null) ? (default!, () => new NullResultValueException())
        : (value, exception) is (_, { }) ? (default!, () => exception)
        : (value!, default(Func<Exception>));

    public static implicit operator Result<T>(T? value) => new(value);
    public static implicit operator Result<T>(Exception exception) => new(default, exception);
    public static implicit operator Result(Result<T> result) => result.Successful ? true : result.Exception;
}