using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class ListingDetails
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public required decimal Price { get; init; }
    public required RentDuration RentDuration { get; init; }
    public required ListingStatus Status { get; init; }
    public required DateOnly CreatedAt { get; init; }
    public required int NumberOfImages { get; init; }
    public required bool HasPendingRequest { get; init; }
    public required bool HasActiveTenancy { get; init; }
    public required int NumberOfTenancies { get; init; }
}