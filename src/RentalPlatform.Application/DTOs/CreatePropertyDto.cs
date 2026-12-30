using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CreatePropertyDto
{
    public string? Name { get; init; }
    public required string State { get; init; }
    public required string City { get; init; }
    public required string StreetAddress { get; init; }
    public required string LGA { get; init; }
    public required PropertyType PropertyType { get; init; }
}