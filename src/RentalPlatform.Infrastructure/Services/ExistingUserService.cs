using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Infrastructure.Identity;

namespace RentalPlatform.Infrastructure.Services;

public class ExistingUserService : IExistingUser
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ExistingUserService(UserManager<ApplicationUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        _userManager = userManager;
    }

    public async Task<bool> CheckExistingUserAsync(string email)
    {
        return await _userManager.FindByEmailAsync(email) is not null;
    }
}