using TicTacToe.Back.Data;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Back.Services;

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
}

var app = bldr.Build();
{

    app.MapGet("/", () => "Hello World!");

    app.Run();
}