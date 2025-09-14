using TicTacToe.Back.Models;

namespace TicTacToe.Back.Services;

public interface IRandomFigureService
{
    Figure GetPlayerFigure(Session session, Figure player);
}
