using TicTacToe.Back.Models;

namespace TicTacToe.Back.Test.Models;

public sealed class SessionTests
{
    [Fact]
    public void MakeSingleMoveTest()
    {
        var session = Session.New(3);
        var move = session.MakeMove(Figure.Cross, Figure.Cross, new(0, 0));

        Assert.Same(session, move.Session);
        Assert.Single(session.Moves);
        Assert.Equal(session.Moves, [move], ReferenceEqualityComparer.Instance);
    }

    [Fact]
    public void SyncSameMoveTest()
    {
        var session = Session.New(3);
        var move = session.MakeMove(Figure.Cross, Figure.Cross, new(0, 0));

        Session.Sync(move);
        Session.Sync(move);
        Session.Sync(move);

        Assert.Single(session.Moves);
        Assert.Equal(session.Moves, [move], ReferenceEqualityComparer.Instance);
    }

    [Fact]
    public void MakeSomeMovesTest()
    {
        var session = Session.New(3);
        var moves = (Move[])[
            session.MakeMove(Figure.Cross, Figure.Cross, new(0, 0)),
            session.MakeMove(Figure.Cross, Figure.Cross, new(1, 1)),
            session.MakeMove(Figure.Cross, Figure.Cross, new(2, 2))];

        Assert.Equal(3, session.Moves.Count());
        Assert.Equal(session.Moves, moves, ReferenceEqualityComparer.Instance);
    }

    [Fact]
    public void MakeNewMoveOnSamePositionTest()
    {
        var session = Session.New(3);
        var position = new Position(0, 0);
        session.MakeMove(Figure.Cross, Figure.Cross, position);

        Assert.Throws<InvalidOperationException>(
            () => session.MakeMove(Figure.Cross, Figure.Cross, position));
    }
}