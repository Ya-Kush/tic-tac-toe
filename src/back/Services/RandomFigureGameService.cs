using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TicTacToe.Back.Common.Exceptions;
using TicTacToe.Back.Common.Results;
using TicTacToe.Back.Data;
using TicTacToe.Back.Models;
using TicTacToe.Back.Services.Options;

namespace TicTacToe.Back.Services;

public sealed class RandomFigureGameService(IOptions<RandomFigureGameOptions> options, GameDbContext dbContext) : IGameService
{
    readonly GameDbContext _db = dbContext;

    public int RandomDelay { get; } = options.Value.Every;
    public float RandomProbability { get; } = options.Value.Probability;
    public int GameSize { get; } = options.Value.Size;

    public IQueryable<Session> Sessions => _db.Sessions;
    public IQueryable<Move> Moves => _db.Moves;

    public async Task<Session> CreateSessionAsync(CancellationToken cancel = default)
    {
        var session = Session.New(GameSize);
        await _db.AddAsync(session, cancel);
        await _db.SaveChangesAsync(cancel);
        return session;
    }

    public async Task<Result<Session>> FindSessionAsync(Guid id, CancellationToken cancel = default)
        => await Sessions.FirstOrDefaultAsync(s => s.Id == id, cancel)
        ?? new EntityNotFoundException().ToResult<Session>();

    public async Task<Result<Move>> MakeMoveAsync(Guid sessionId, Figure player, Position position, CancellationToken cancel = default)
        => await FindSessionAsync(sessionId, cancel).AsValueTask()
            .BindAsync(s => s.IsEnded ? new InvalidOperationException($"The game session is done.").ToResult<Session>() : s)
            .BindAsync(s => Result.Try(() => s.MakeMove(player, GetPlayerFigure(s, player), position)))
            .PeekAsync(move => { if (IsWinning(move)) move.Session.SetWinner(move.Figure); })
            .PeekAsync(async _ => await _db.SaveChangesAsync(cancel));

    Figure GetPlayerFigure(Session session, Figure player)
        => RandomDelay > 0
        && (session.Moves.Count() % RandomDelay == RandomDelay - 1)
        && Random.Shared.NextDouble() < RandomProbability
        ? player.Opposite() : player;

    internal static bool IsWinning(Move move)
    {
        var size = move.Session.Size;
        bool isSame(Move m) => m.Figure == move.Figure;
        bool onSameRow(Move m) => m.Position.Row == move.Position.Row;
        bool onSameColumn(Move m) => m.Position.Column == move.Position.Column;
        bool onMainDiagonal(Move m) => m.Position.Row == m.Position.Column;
        bool onAntiDiagonal(Move m) => m.Position.Row + m.Position.Column == size-1;
        lock (move.Session.Moves)
        {
            var moves = move.Session.Moves;
            return moves.Where(onSameRow).Count(isSame) == size
                || moves.Where(onSameColumn).Count(isSame) == size
                || (onMainDiagonal(move) && moves.Where(onMainDiagonal).Count(isSame) == size)
                || (onAntiDiagonal(move) && moves.Where(onAntiDiagonal).Count(isSame) == size);
        }
    }
}