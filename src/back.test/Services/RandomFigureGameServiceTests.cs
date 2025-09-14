using System.Runtime.CompilerServices;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TicTacToe.Back.Common.Results;
using TicTacToe.Back.Data;
using TicTacToe.Back.Models;
using TicTacToe.Back.Services;
using TicTacToe.Back.Services.Options;

namespace TicTacToe.Back.Test.Services;

public sealed class RandomFigureGameServiceTests : IDisposable
{
    SqliteConnection? _connection;
    SqliteConnection GetSqliteConnection(string name)
    {
        if (_connection is { }) return _connection;

        var sqliteConBldr = new SqliteConnectionStringBuilder
        {
            DataSource = name,
            Mode = SqliteOpenMode.Memory,
            Cache = SqliteCacheMode.Shared
        };

        _connection = new SqliteConnection(sqliteConBldr.ConnectionString);
        _connection.Open();
        return _connection;
    }

    RandomFigureGameService GetRandomFigureGameService(int size, RandomFigureOptions options, [CallerMemberName] string? name = null)
    {
        var dbOpts = new DbContextOptionsBuilder<GameDbContext>().UseSqlite(GetSqliteConnection(name ??= "shared")).Options;
        var dbContext = new GameDbContext(dbOpts);
        dbContext.Database.EnsureCreated();
        var rfs = new RandomFigureService(Options.Create(options));
        var go = Options.Create(new GameOptions { Size = size });
        var service = new RandomFigureGameService(go, rfs, dbContext);
        return service;
    }
    static Session GetSessionWithMoves(Figure[][] field)
    {
        var size = field.Length;
        var session = Session.New(size);

        for (int i = 0; i < size; i++) if (field[i].Length != size) throw new ArgumentOutOfRangeException(nameof(field));
            else for (int j = 0; j < size; j++) if (field[i][j] is not Figure.None)
                        session.MakeMove(field[i][j], field[i][j], new(i, j));
        return session;
    }

    [Fact]
    public async Task CreateSingleSessionTest()
    {
        var size = 3;
        var service = GetRandomFigureGameService(size, new() { Every = 0 });
        var session = await service.CreateSessionAsync();

        Assert.Single(service.Sessions);
        Assert.Same(session, service.Sessions.Single());
        Assert.Equal(size, session.Size);
    }

    [Fact]
    public async Task CreateSomeSessionsTest()
    {
        var service = GetRandomFigureGameService(3, new() { Every = 0 });
        var sessions = (Session[])[
            await service.CreateSessionAsync(),
            await service.CreateSessionAsync(),
            await service.CreateSessionAsync()];

        Assert.Equal(sessions.Length, service.Sessions.Count());
        Assert.Equal(sessions, service.Sessions);
    }

    [Fact]
    public async Task FindSessionTest()
    {
        var service = GetRandomFigureGameService(3, new() { Every = 0 });
        var session = await service.CreateSessionAsync();
        for (var i = 0; i < 5; i++) await service.CreateSessionAsync();

        var foundSessionRes = await service.FindSessionAsync(session.Id);
        var wrongSessionRes = await service.FindSessionAsync(Guid.Empty);

        Assert.True(foundSessionRes.Successful);
        Assert.True(wrongSessionRes.Failure);
        Assert.Same(session, foundSessionRes.Value);
    }

    [Fact]
    public async Task MakeSomeMovesForDifferentSessionsTest()
    {
        var service = GetRandomFigureGameService(3, new() { Every = 0 });
        var sessions = (Session[])[
            await service.CreateSessionAsync(),
            await service.CreateSessionAsync(),
            await service.CreateSessionAsync()];

        List<Result<Move>> moveResults = [];
        foreach (var (s, i) in sessions.Select((s, i) => (s, i)))
        {
            moveResults.Add(await service.MakeMoveAsync(s.Id, Figure.Cross, new(i, 0)));
            moveResults.Add(await service.MakeMoveAsync(s.Id, Figure.Cross, new(i, 1)));
            moveResults.Add(await service.MakeMoveAsync(s.Id, Figure.Cross, new(i, 2)));
        }

        Assert.Equal(9, moveResults.Count);
        Assert.True(moveResults.All(m => m.Successful), "At least one move was failuer.");
        var moves = moveResults.Select(m => m.Value).ToArray();
        Assert.Equal(moves.OrderBy(m => m.Id), sessions.SelectMany(s => s.Moves).OrderBy(m => m.Id));
        Assert.Equal(moves.OrderBy(m => m.Id), service.Moves.OrderBy(m => m.Id));
    }

    [Fact]
    public async Task MakeSomeMovesWithRandomizationTest()
    {
        var options = new RandomFigureOptions { Every = 1, Probability = 1F };
        var service = GetRandomFigureGameService(3, options);
        var session = await service.CreateSessionAsync();
        var figure = Figure.Cross;
        var movesResults = (Result<Move>[])[
            await service.MakeMoveAsync(session.Id, figure, new(0,0)),
            await service.MakeMoveAsync(session.Id, figure, new(0,1)),
            await service.MakeMoveAsync(session.Id, figure, new(0,2))];

        Assert.True(movesResults.All(mr => mr.Successful));
        var moves = movesResults.Select(mr => mr.Value).ToArray();
        Assert.True(moves.All(m => m.Player == figure));
        Assert.True(moves.All(m => m.Figure != figure));
    }

    [Fact]
    public void IsWinningTest() => IsWinningDataSet().ForEach(set =>
    {
        var (name, pos, invert, figures) = set;
        var session = GetSessionWithMoves(figures);
        var move = session.Moves.Single(m => m.Position == pos);
        var res = RandomFigureGameService.IsWinning(move);

        Assert.True(invert ? !res : res, $"{nameof(IsWinningTest)}_{name}: was {invert}");
    });
    static List<(string caseName, Position pos, bool invert, Figure[][] figures)> IsWinningDataSet()
    {
        Figure o, x, _; (o, x, _) = (Figure.Circle, Figure.Cross, default);
        return
        [
            ("MainDiagonal", new(2, 2), false, [
                [o,x,o],
                [x,o,x],
                [x,x,o]]),

            ("AntiDiagonal", new(0, 2), false, [
                [o,x,o],
                [x,o,x],
                [o,x,x]]),

            ("Row", new(1, 2), false, [
                [x,x,o],
                [o,o,o],
                [x,o,x]]),

            ("Column", new(2, 1), false, [
                [x,o,x],
                [x,o,o],
                [o,o,x]]),

            ("Wrong", new(1, 1), true, [
                [o,o,x],
                [x,x,o],
                [o,x,o]])
        ];
    }

    [Fact]
    public async Task MakeWinningMoveTest()
    {
        var service = GetRandomFigureGameService(3, new());
        var session = await service.CreateSessionAsync();
        var figure = Figure.Cross;
        var moveResults = (Result<Move>[])[
            await service.MakeMoveAsync(session.Id, figure, new(0, 0)),
            await service.MakeMoveAsync(session.Id, figure, new(0, 1)),
            await service.MakeMoveAsync(session.Id, figure, new(0, 2))];

        Assert.True(moveResults.All(mr => mr.Successful));
        Assert.True(session.IsEnded);
        Assert.Equal(figure, session.Winner);
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}