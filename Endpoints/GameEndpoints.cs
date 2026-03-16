using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Entities;
using WebApplication1.Mapper;

public static class GameEndpoints
{
    const string GetGameEndPoint = "GetGame";

    #region  Static Data
    private static WebAppDto dto_1 = new WebAppDto(1, "s_f", "fight", new DateOnly(1992, 7, 15));
    private static WebAppDto dto_3 = new WebAppDto(3, "s_f_2", "sports", new DateOnly(2022, 9, 20));
    private static WebAppDto dto_2 = new WebAppDto(2, "s_f_1", "paly", new DateOnly(2001, 9, 30));
    private static readonly List<WebAppDto> webApps = [dto_1, dto_2, dto_3];
    #endregion

    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games").WithParameterValidation();
        //Get  "/games"
        group.MapGet("/", (GameStoreContext dbContext) =>
        dbContext.Games
                .Include(game => game.Genre)
                .Select(game => game.ToDto())
                .AsNoTracking());

        group.MapGet("/{id}", (int id, GameStoreContext dbContext) =>
        {
            Game? game = dbContext.Games.Find(id);
            return game is null ?
            Results.NotFound() : Results.Ok(game.ToGameDetailsDto());
        })
        .WithName(GetGameEndPoint);

        group.MapPost("/", (CreateWebAppDto createWebAppDto, GameStoreContext dbContext) =>
        {
            Game game = createWebAppDto.ToEntity();
            //game.Genre = dbContext.Genres.Find(createWebAppDto.GenreId); 

            dbContext.Games.Add(game);
            dbContext.SaveChanges();

            return Results.CreatedAtRoute(
                GetGameEndPoint,
                new { id = game.Id },
                game.ToGameDetailsDto());
        });

        group.MapPut("/{id}", (int id, UpdateWebAppDto updateWebAppDto, GameStoreContext dbContext) =>
        {
            var existingGame = dbContext.Games.Find(id);

            //var idx = webApps.FindIndex(webapp => webapp.Id == id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            dbContext.Entry(existingGame)
                     .CurrentValues.SetValues(updateWebAppDto.ToEntity(id));

            dbContext.SaveChanges();

            return Results.NoContent();
        });


        group.MapDelete("/{id}", (int id, GameStoreContext dbContext) =>
        {
            dbContext.Games
                     .Where(game => game.Id == id)
                     .ExecuteDelete();

            return Results.NoContent();
        });

        return group;
    }
}