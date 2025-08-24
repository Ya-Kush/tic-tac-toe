using TicTacToe.Back.Data;
using Microsoft.EntityFrameworkCore;

var bldr = WebApplication.CreateBuilder(args);
var conf = bldr.Configuration;
var env = bldr.Environment;

var srvs = bldr.Services;
{
    srvs.AddDbContext<TicTacToeDbContext>(opts => opts.UseSqlite("Data Source = Game.db"));
}

var app = bldr.Build();
{

    app.MapGet("/", () => "Hello World!");

    app.Run();
}