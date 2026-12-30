using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CreatedTenancy
{
    public required int RentalRequestId { get; init; }
    public required DateOnly StartDate { get; init; }
    public required DateOnly EndDate { get; init; }
    public required decimal RentalAmount { get; init; }
    public required RentDuration Duration { get; init; }
    public required TenancyStatus Status { get; init; }
}