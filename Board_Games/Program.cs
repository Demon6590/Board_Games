using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebApplication5;

const string version = "v1";
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint($"/openapi/{version}.json", version);
    });
}

var board_games = BoardGame.ReadFromFile("BoardGames.json");

app.UseHttpsRedirection();
const string url = $"/api/{version}/boardgames";
var apiboard_game = app.MapGroup(url)
    .WithTags("Board games");
apiboard_game.MapGet("/", () => 
    {
        var activeGames = board_games.Where(game => !game.ItDeleted).ToList();
        
        return activeGames.Count == 0 
            ? Results.NoContent() 
            : Results.Ok(activeGames);
    })
    .WithName("Get Board games")
    .Produces(StatusCodes.Status204NoContent)
    .Produces<List<BoardGame>>(StatusCodes.Status200OK);
apiboard_game.MapGet("/{id:guid}", (Guid id) =>
{
    board_games = BoardGame.ReadFromFile("BoardGames.json");
    var existingGame = board_games?.FirstOrDefault(g => g.Id == id);
    if (existingGame == null) return Results.NotFound();
    if (existingGame.ItDeleted) return Results.StatusCode(410);
    
    return Results.Ok(existingGame);
}).WithName("Get Board games by id")
.Produces<BoardGame>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)        
.Produces(StatusCodes.Status410Gone);

apiboard_game.MapDelete("/delete/{id:guid}", (Guid id) =>
{
        board_games = BoardGame.ReadFromFile("BoardGames.json");
        var existingGame = board_games?.FirstOrDefault(g => g.Id == id);
        if (existingGame == null) return Results.NotFound();
        if (existingGame.ItDeleted) return Results.StatusCode(410);
    
        existingGame.ItDeleted = true;
        return Results.Ok(existingGame);
    }).WithName("Delete Board games")
    .Produces<BoardGame>(StatusCodes.Status200OK)     
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status410Gone);


apiboard_game.MapPost("/Post", (BoardGame board_game) =>
    {
        var newBoard_game = new BoardGame()
        {
            NameGame = board_game.NameGame,
            Publisher = board_game.Publisher,
            YearOfManufacture = board_game.YearOfManufacture,
            ItDeleted = board_game.ItDeleted
        };
        board_games.Add(newBoard_game);
        return Results.Created($"{url}/{newBoard_game.NameGame}", newBoard_game);
    })
    .WithName("Post Board games")
    .Produces<BoardGame>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest);
app.Run();