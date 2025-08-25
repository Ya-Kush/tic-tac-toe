namespace TicTacToe.Back.Common.Exceptions;

public class NullResultValueException(string? message = null) : Exception(message);