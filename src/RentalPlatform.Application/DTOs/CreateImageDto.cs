namespace RentalPlatform.Application.DTOs;

public class CreateImageDto
{
    public required string ImageUrl { get; init; }
    public required bool IsPrimary { get; init; }
    public required int DisplayOrder { get; init; }
    public required int ListingId { get; init; }
}
