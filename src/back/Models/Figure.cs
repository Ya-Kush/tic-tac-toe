namespace TicTacToe.Back.Models;

public enum Figure { None, Circle, Cross }

public static class FigureMethods
{
    public static Figure Opposite(this Figure figure) => figure switch
    {
        Figure.Circle => Figure.Cross,
        Figure.Cross => Figure.Circle,
        _ => Figure.None
    };
}