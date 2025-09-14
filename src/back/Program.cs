using TicTacToe.Back.Data;
using Microsoft.EntityFrameworkCore;
using TicTacToe.Back.Services;
using TicTacToe.Back.Services.Options;

var bldr = WebApplication.CreateBuilder(args);
{
    bldr.WebHost.UseKestrel(opts => opts.AddServerHeader = false);
    if (bldr.Environment.IsDevelopment())
        bldr.Host.UseDefaultServiceProvider(opts => opts.ValidateOnBuild = opts.ValidateScopes = true);
}

var srvs = bldr.Services;
{
    srvs.AddDbContext<GameDbContext>(opts => opts.UseSqlite("Data Source = Game.db"));

    srvs.AddOptions<GameOptions>()
        .BindConfiguration(GameOptions.SectionName)
        .ValidateDataAnnotations()
        .ValidateOnStart();

    srvs.AddOptions<RandomFigureOptions>()
        .BindConfiguration(RandomFigureOptions.SectionName)
        .ValidateDataAnnotations()
        .ValidateOnStart();

    srvs.AddScoped<IRandomFigureService, RandomFigureService>();
    srvs.AddScoped<IGameService, RandomFigureGameService>();

    srvs.AddHealthChecks();
}

var app = bldr.Build();
{
    app.MapHealthChecks("/health");

    app.MapGet("/", () => "Hello World!");

    app.Run();
}