namespace RentalPlatform.Application.DTOs;

public class CreateTenancy
{
    public required DateOnly StartDate { get; init; }
    public required decimal RentalAmount { get; init; }
}
