using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs
{
    public class CreateListingDto
    {
        public required string Title { get; init; }
        public string? Description { get; init; }
        public required decimal Price { get; init; }
        public required RentDuration RentDuration { get; init; }
        public required int PropertyId { get; init; }
    }
}
