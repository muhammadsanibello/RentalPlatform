using RentalPlatform.Application.DTOs;

namespace RentalPlatform.Application.Abstractions;

public interface IUserAccountService
{
    Task<RegisteredUser> RegisterUserAsync(RegisterRequest registerUser);
}