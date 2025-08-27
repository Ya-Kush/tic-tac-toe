using System.ComponentModel.DataAnnotations;

namespace TicTacToe.Back.Services;

public sealed class GameOptions
{
    public const string SectionName = nameof(GameOptions);

    [Required, Range(3, int.MaxValue)]
    public int Size { get; init; }
}