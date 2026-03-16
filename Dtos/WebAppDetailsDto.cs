namespace WebApplication1.Dtos;

public record class WebAppDetailsDto(
    int Id,
    string name, 
    int genreId,
    DateOnly releaseData);
