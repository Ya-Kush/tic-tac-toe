namespace TicTacToe.Back.Common.Exceptions;

public class FailureResultException(string? message = null) : Exception(message);