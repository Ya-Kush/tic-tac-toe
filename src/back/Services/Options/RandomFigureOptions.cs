using System.ComponentModel.DataAnnotations;

namespace TicTacToe.Back.Services.Options;

public sealed class RandomFigureOptions
{
    public const string SectionName = "Options.RandomFigure";

    [Required, Range(0, int.MaxValue)]
    public int Every { get; set; }

    [Required, Range(0, 1)]
    public float Probability { get; set; }
}
