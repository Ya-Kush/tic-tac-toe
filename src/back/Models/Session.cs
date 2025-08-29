namespace TicTacToe.Back.Models;

public sealed class Session
{
    public Guid Id { get; }
    public int Size { get; }
    public Figure? Winner { get; private set; }

    public bool IsEnded => Winner is { };

    readonly HashSet<Move> _moves = new(ReferenceEqualityComparer.Instance);
    public IEnumerable<Move> Moves => _moves;

    Session(Guid id, int size, Figure? winner) => (Id, Size, Winner) = (id, size, winner);

    public static Session New(int size)
        => size < 0 ? throw new ArgumentOutOfRangeException(nameof(size), "Must be not negative.")
        : new(Guid.CreateVersion7(), size, null);

    public Move MakeMove(Figure player, Figure figure, Position position) => Move.New(this, player, figure, position);
    public void SetWinner(Figure winner) => Winner = IsEnded ? throw new InvalidOperationException() : winner;

    internal static Move Sync(Move move)
    {
        if (!move.Session._moves.Contains(move) && move.Session._moves.Any(m => m.Position == move.Position))
            throw new InvalidOperationException($"{nameof(Moves)} already contains move with the same {nameof(move.Position)}.");
        move.Session._moves.Add(move);
        return move;
    }
}