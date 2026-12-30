namespace RentalPlatform.Application.DTOs;

public class CreatedImage
{
    public required int Id { get; init; }
    public required string ImageUrl { get; init; }
    public required bool IsPrimary { get; init; }
    public required DateTime CreatedAt { get; init; }
}
