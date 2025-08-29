using System.ComponentModel.DataAnnotations;

namespace TicTacToe.Back.Services.Options;

public sealed class GameOptions
{
    public const string SectionName = "Options.Game";

    [Required, Range(0, int.MaxValue)]
    public int Size { get; set; }
}