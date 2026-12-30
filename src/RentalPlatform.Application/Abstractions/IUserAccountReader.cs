using RentalPlatform.Application.DTOs;

namespace RentalPlatform.Application.Abstractions;

public interface IUserAccountReader
{
    Task<UserAccountInfo?> GetUserAccountInfoAsync(int userId);
    Task<CurrentUserResponse?> GetCurrentUserInfoAsync(int userId);
}