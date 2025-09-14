using Microsoft.Extensions.Options;
using TicTacToe.Back.Models;
using TicTacToe.Back.Services.Options;

namespace TicTacToe.Back.Services;

public sealed class RandomFigureService(IOptions<RandomFigureOptions> options) : IRandomFigureService
{
    public int RandomDelay { get; } = options.Value.Every;
    public float RandomProbability { get; } = options.Value.Probability;

    public Figure GetPlayerFigure(Session session, Figure player)
        => RandomDelay > 0
        && (session.Moves.Count() % RandomDelay == RandomDelay - 1)
        && Random.Shared.NextDouble() < RandomProbability
        ? player.Opposite() : player;
}
