using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CreateReviewDto
{
    public required ReviewDecision Decision { get; init; }
    public string? Comment { get; init; }
    public required int ListingId { get; init; }
}