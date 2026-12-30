using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Infrastructure.Identity;

namespace RentalPlatform.Infrastructure.Services;

public class UserAccountReader : IUserAccountReader
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserAccountReader(UserManager<ApplicationUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        _userManager = userManager;
    }

    public async Task<UserAccountInfo?> GetUserAccountInfoAsync(int userId)
    {
        var account = await _userManager.FindByIdAsync(userId.ToString());

        if (account is null)
        {
            return null;
        }

        return new UserAccountInfo
        {
            AccountType = account.AccountType,
            AccountStatus = account.AccountStatus
        };
    }

    public async Task<CurrentUserResponse?> GetCurrentUserInfoAsync(int userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return null;
        }

        var userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Count == 0)
        {
            throw new InvalidOperationException("The user has no assigned role.");
        }

        return new CurrentUserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            AccountType = user.AccountType,
            AccountStatus = user.AccountStatus,
            Roles = userRoles.ToArray()
        };
    }
}