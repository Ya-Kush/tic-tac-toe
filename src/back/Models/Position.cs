namespace TicTacToe.Back.Models;

public readonly record struct Position
{
    public int Row { get; }
    public int Column { get; }
    public Position(int row, int column) => (Row, Column)
        = row < 0 ? throw new ArgumentOutOfRangeException(nameof(row), "Must be not negative")
        : column < 0 ? throw new ArgumentOutOfRangeException(nameof(column), "Must be not negative")
        : (row, column);
}