using System.Buffers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TicTacToe.Back.Common.Exceptions;
using TicTacToe.Back.Common.Results;
using TicTacToe.Back.Data;
using TicTacToe.Back.Models;

namespace TicTacToe.Back.Services;

public sealed class RandomFigureGameService(IOptions<GameOptions> options, GameDbContext dbContext) : IGameService
{
    public readonly GameDbContext _db = dbContext;
    public readonly int _gameSize = options.Value.Size;

    public IQueryable<Session> Sessions => _db.Sessions;
    public IQueryable<Move> Moves => _db.Moves;

    public async Task<Session> CreateSessionAsync(CancellationToken cancel = default)
    {
        var session = Session.New(_gameSize);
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
            .PeekAsync(move => { if (IsWinnig(move)) move.Session.SetWinner(move.Figure); })
            .PeekAsync(async _ => await _db.SaveChangesAsync(cancel));

    static Figure GetPlayerFigure(Session session, Figure player) => session.Moves.Count() % 3 is 2 && Random.Shared.Next(100) < 10 ? player.Swap() : player;

    static bool IsWinnig(Move move)
    {
        var size = move.Session.Size;
        Move[] moves;
        lock (move.Session.Moves)
        {
            moves = ArrayPool<Move>.Shared.Rent(move.Session.Moves.Count());
            var enumor = move.Session.Moves.GetEnumerator();
            for (var i = 0; enumor.MoveNext(); i++) moves[i] = enumor.Current;
        }
        var res = (moves.GroupBy(m => m.Position.Row).Any(g => g.Count(m => m.Figure == move.Figure) == size))
            || (moves.GroupBy(m => m.Position.Column).Any(g => g.Count(m => m.Figure == move.Figure) == size))
            || (move.Position.Row == move.Position.Column && moves.Where(m => m.Position.Row == m.Position.Column).Count() == size)
            || (move.Position.Row + move.Position.Column == size && moves.Where(m => m.Position.Row + m.Position.Column == size).Count() == size);
        ArrayPool<Move>.Shared.Return(moves, true);
        return res;
    }
}