using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.DTOs;

public class UserAccountInfo
{
    public required AccountType AccountType { get; init; }
    public required AccountStatus AccountStatus { get; init; }
}