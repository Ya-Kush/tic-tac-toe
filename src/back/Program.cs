using TicTacToe.Back.Data;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Back.Services;
using TicTacToe.Back.Services.Options;

var bldr = WebApplication.CreateBuilder(args);
var conf = bldr.Configuration;
var env = bldr.Environment;

var srvs = bldr.Services;
{
    srvs.AddDbContext<GameDbContext>(opts => opts.UseSqlite("Data Source = Game.db"));

    srvs.AddOptions<GameOptions>()
        .BindConfiguration(GameOptions.SectionName)
        .ValidateDataAnnotations()
        .ValidateOnStart();

    srvs.ConfigureOptions<ConfigureRandomGameOptions>();
    srvs.AddOptions<RandomFigureGameOptions>()
        .ValidateDataAnnotations()
        .ValidateOnStart();

    srvs.AddScoped<IGameService, RandomFigureGameService>();
}

var app = bldr.Build();
{

    app.MapGet("/", () => "Hello World!");

    app.Run();
}