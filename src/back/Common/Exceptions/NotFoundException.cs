namespace TicTacToe.Back.Common.Exceptions;

public class NotFoundException(string? message = null) : Exception(message);
public class EntityNotFoundException(string? message = null) : NotFoundException(message);