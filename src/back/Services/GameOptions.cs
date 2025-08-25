using System.ComponentModel.DataAnnotations;

namespace TicTacToe.Back.Services;

public sealed class GameOptions
{
    public const string SectionName = nameof(GameOptions);

    [Required, Range(3, uint.MaxValue)]
    public uint Size { get; init; }
}