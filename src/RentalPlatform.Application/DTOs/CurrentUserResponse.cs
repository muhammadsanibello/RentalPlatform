using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class CurrentUserResponse
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required AccountType AccountType { get; init; }
    public required AccountStatus AccountStatus { get; init; }
    public required IReadOnlyCollection<string> Roles { get; init; }
}
