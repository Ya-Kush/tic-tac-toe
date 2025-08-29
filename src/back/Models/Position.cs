namespace TicTacToe.Back.Models;

public readonly record struct Position
{
    public int Row { get; init => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Row), "Must be not negative") : value; }
    public int Column { get; init => field = value < 0 ? throw new ArgumentOutOfRangeException(nameof(Column), "Must be not negative") : value; }
    public Position(int row, int column) => (Row, Column) = (row, column);
}