using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CreatedReview
{
    public required int Id { get; init; }
    public required ReviewDecision Decision { get; init; }
    public string? Comment { get; init; }
    public required DateTime ReviewedAt { get; init; }
    public required int ListingId { get; init; }
}
