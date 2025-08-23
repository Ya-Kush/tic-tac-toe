namespace TicTacToe.Back.Models;

public sealed class Move
{
    public Guid Id { get; }
    public Guid SessionId { get; }
    public Figure Player { get; }
    public Figure Figure { get; }

    public Position Position { get; private init; }
    public Session Session { get; private init; } = null!;

    Move(Guid id, Guid sessionId, Figure player, Figure figure)
        => (Id, SessionId, Player, Figure) = (id, sessionId, player, figure);

    public static Move New(Session session, Figure player, Figure figure, Position position)
        => position.Row >= session.Size || position.Column >= session.Size ? throw new ArgumentOutOfRangeException(nameof(position))
        : player is Figure.None ? throw new ArgumentException(null, nameof(player))
        : figure is Figure.None ? throw new ArgumentException(null, nameof(figure))
        : Session.Sync(new(Guid.CreateVersion7(), session.Id, player, figure) { Session = session, Position = position });
}