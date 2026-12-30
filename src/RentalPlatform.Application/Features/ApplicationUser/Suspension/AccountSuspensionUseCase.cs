using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.ApplicationUser.Suspension;

public class AccountSuspensionUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IAccountSuspension _accountSuspension;
    private readonly IUserAccountReader _userAccountReader;

    public AccountSuspensionUseCase(ICurrentUser currentUser, IAccountSuspension accountSuspension, IUserAccountReader userAccountReader)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(accountSuspension);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        _currentUser = currentUser;
        _accountSuspension = accountSuspension;
        _userAccountReader = userAccountReader;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to suspend another user.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        } 

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can suspend another user.");
        }

        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException("Only administrators can suspend a user accounts.");
        }
    }

    public async Task SuspendAsync(int userId)
    {
        await CheckEligibilityAsync();

        if (_currentUser.UserId == userId)
        {
            throw new ForbiddenException("Administrators cannot suspend themselves.");
        }

        await _accountSuspension.SuspendAsync(userId);
    }
}