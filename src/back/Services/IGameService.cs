using TicTacToe.Back.Common.Results;
using TicTacToe.Back.Models;

namespace TicTacToe.Back.Services;

public interface IGameService
{
    Task<Session> CreateSessionAsync(CancellationToken cancel = default);
    Task<Result<Session>> FindSessionAsync(Guid id, CancellationToken cancel = default);
    Task<Result<Move>> MakeMoveAsync(Guid sessionId, Figure player, Position position, CancellationToken cancel = default);
}
