using System.ComponentModel.DataAnnotations;

namespace TicTacToe.Back.Services.Options;

public sealed class RandomFigureGameOptions
{
    public const string SectionName = "Options.RandomFigureGame";

    public int Size { get; set; }

    [Required, Range(0, int.MaxValue)]
    public int Every { get; set; }

    [Required, Range(0, 1)]
    public float Probability { get; set; }
}
