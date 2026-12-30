using RentalPlatform.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RentalPlatform.Application.DTOs;

public class RegisterRequest
{
    public required string FirstName { get; init; }
    public string? MiddleName { get; init; }
    public required string LastName { get; init; }
    public required AccountType AccountType {  get; init; }

    [Required]
    [EmailAddress]
    public required string Email { get; init; }
    public string? PhoneNumber { get; init; }
    public required string Password { get; init; }
}