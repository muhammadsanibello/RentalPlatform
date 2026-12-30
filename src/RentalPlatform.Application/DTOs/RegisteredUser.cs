using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class RegisteredUser
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public string? MiddleName { get; init; }
    public required string LastName { get; init; }
    public required AccountType AccountType { get; init; }
    public required string Email { get; init; }
    public string? PhoneNumber { get; init; }
}