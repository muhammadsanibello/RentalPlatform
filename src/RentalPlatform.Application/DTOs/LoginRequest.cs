using System.ComponentModel.DataAnnotations;

namespace RentalPlatform.Application.DTOs;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public required string Email { get; init; }
    public required string Password { get; init; }
}