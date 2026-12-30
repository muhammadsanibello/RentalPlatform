using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.ApplicationUser.Deactivation;

public class AdminDeactivateAccountUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IAdminDeactivateAccount _adminDeactivateAccount;

    public AdminDeactivateAccountUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IAdminDeactivateAccount adminDeactivateAccount)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        ArgumentNullException.ThrowIfNull(adminDeactivateAccount);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _adminDeactivateAccount = adminDeactivateAccount;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can deactivate other accounts.");
        }

        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException("Only admin can deactivate other accounts.");
        }
    }

    public async Task DeactivateAsync(int userId)
    {
        await CheckEligibilityAsync();

        if (_currentUser.UserId == userId)
        {
            throw new ForbiddenException("Administrators cannot deactivate themselves.");
        }

        await _adminDeactivateAccount.DeactivateAsync(userId);
    }
}