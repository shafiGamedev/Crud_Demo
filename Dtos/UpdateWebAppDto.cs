using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Dtos;

public record class UpdateWebAppDto(
    [Required][StringLength(50)] string name,
    int GenreId,
    DateOnly releaseData);
