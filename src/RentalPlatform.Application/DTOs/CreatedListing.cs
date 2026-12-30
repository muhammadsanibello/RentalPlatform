using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CreatedListing
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required decimal Price { get; init; }
    public required RentDuration RentDuration { get; init; }
    public required ListingStatus Status { get; init; }
    public required DateTime CreatedAt { get; init; }
}