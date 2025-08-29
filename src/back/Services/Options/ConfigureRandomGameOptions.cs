using Microsoft.Extensions.Options;

namespace TicTacToe.Back.Services.Options;

public sealed class ConfigureRandomGameOptions(
    IConfiguration config,
    IOptions<GameOptions> gameOptions
) : IConfigureNamedOptions<RandomFigureGameOptions>
{
    public void Configure(RandomFigureGameOptions options) => Configure(null, options);
    public void Configure(string? name, RandomFigureGameOptions options)
    {
        var section = config.GetSection(RandomFigureGameOptions.SectionName);
        options.Every = section.GetValue<int>(nameof(RandomFigureGameOptions.Every));
        options.Probability = section.GetValue<float>(nameof(RandomFigureGameOptions.Probability));
        options.Size = gameOptions.Value.Size;
    }
}
