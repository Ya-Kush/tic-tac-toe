using TicTacToe.Back.Common.Exceptions;

namespace TicTacToe.Back.Common.Results;

public readonly partial record struct Result
{
    readonly Func<Exception>? _exceptor;

    public Exception Exception => Failure ? _exceptor!() : throw new InvalidOperationException();
    public bool Successful => Exception is null;
    public bool Failure => Exception is { };

    public Result() => _exceptor = () => new UninitailizedException();
    Result(Exception? exception = null) => _exceptor = exception is { } ? () => exception : null;

    public static implicit operator Result(bool success) => new(success ? null : new FailureResultException());
    public static implicit operator Result(Exception exception) => new(exception);
}