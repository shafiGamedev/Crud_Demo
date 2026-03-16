namespace WebApplication1.Dtos;

public record class WebAppDto(
    int Id,
    string name, 
    string genre,
    DateOnly releaseData);
