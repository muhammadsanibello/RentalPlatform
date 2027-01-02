using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class UpdateListingDto
{
    public string? NewTitle { get; init; }
    public string? NewDescription { get; init; }
    public decimal? NewPrice { get; init; }
    public RentDuration? NewRentDuration { get; init; }
}
