using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class PropertyDetails
{
    public required int Id { get; init; }
    public string? Name { get; init; }
    public required string State { get; init; }
    public required string City { get; init; }
    public required string LGA { get; init; }
    public required string StreetAddress { get; init; }
    public required PropertyType PropertyType { get; init; }
    public required PropertyAvailabilityStatus AvailabilityStatus { get; init; }
    public required DateOnly CreatedAt { get; init; }
    public required bool HasActiveListing { get; init; }
}