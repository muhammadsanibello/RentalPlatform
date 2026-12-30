using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CreatedRentalRequest
{
    public required int Id { get; init; }
    public required DateTime SubmittedAt { get; init; }
    public required RentalRequestStatus Status { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public required int ListingId { get; init; }
}