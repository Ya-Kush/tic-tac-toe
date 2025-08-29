using TicTacToe.Back.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TicTacToe.Back.Data;

public sealed class GameDbContext(DbContextOptions<GameDbContext> opts) : DbContext(opts)
{
    public DbSet<Session> Sessions { get; private init; }
    public DbSet<Move> Moves { get; private init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder
        .UsePropertyAccessMode(PropertyAccessMode.FieldDuringConstruction)
        .Entity<Session>(OnSessionCreating)
        .Entity<Move>(OnMoveCreating);

    void OnSessionCreating(EntityTypeBuilder<Session> session)
    {
        session.HasKey(s => s.Id).HasName($"{nameof(Session)}Id");
        session.Property(s => s.Id).ValueGeneratedNever();
        session.Property(s => s.Size);
        session.Property(s => s.Winner);
        session.HasMany(s => s.Moves).WithOne(m => m.Session).OnDelete(DeleteBehavior.Cascade);
        session.Navigation(s => s.Moves).AutoInclude();
    }
    void OnMoveCreating(EntityTypeBuilder<Move> move)
    {
        move.HasKey(m => m.Id).HasName($"{nameof(Move)}Id");
        move.Property(m => m.Id).ValueGeneratedNever();
        move.Property(m => m.Player);
        move.Property(m => m.Figure);
        move.ComplexProperty(m => m.Position, position =>
        {
            position.Property(p => p.Column).HasColumnName(nameof(Position.Column));
            position.Property(p => p.Row).HasColumnName(nameof(Position.Row));
        });
        move.HasOne(m => m.Session).WithMany(s => s.Moves).HasForeignKey(m => m.SessionId);
        move.Navigation(m => m.Session).AutoInclude();
    }
}