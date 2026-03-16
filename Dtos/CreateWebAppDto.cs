using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos;

public record class CreateWebAppDto(
    [Required][StringLength(50)] string Name,
    int GenreId,
    DateOnly ReleaseDate
    );
