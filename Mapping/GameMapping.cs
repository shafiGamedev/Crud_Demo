using WebApplication1.Dtos;
using WebApplication1.Entities;

namespace WebApplication1.Mapper;

public static class GameMapping
{
    public static Game ToEntity(this CreateWebAppDto createWebAppDto)
    {
        return new Game()
        { 
            Name = createWebAppDto.Name,
            GenreId = createWebAppDto.GenreId,
            ReleaseDate = createWebAppDto.ReleaseDate
        };
    }

    public static Game ToEntity(this UpdateWebAppDto createWebAppDto, int id)
    {
        return new Game()
        { 
            Id = id,
            Name = createWebAppDto.name,
            GenreId = createWebAppDto.GenreId,
            ReleaseDate = createWebAppDto.releaseData
        };
    }

    public static WebAppDto ToDto(this Game game)
    {
        return new(
            game.Id,
            game.Name,
            game.Genre!.Name,
            game.ReleaseDate
        );
    }


    public static WebAppDetailsDto ToGameDetailsDto(this Game game)
    {
        return new(
            game.Id,
            game.Name,
            game.GenreId,
            game.ReleaseDate
        );
    }
}
