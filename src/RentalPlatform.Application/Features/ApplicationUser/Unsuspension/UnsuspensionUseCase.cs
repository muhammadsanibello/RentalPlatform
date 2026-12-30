using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.ApplicationUser.Unsuspension;

public class UnsuspensionUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IAccountUnsuspension _accountUnsuspension;
    private readonly IUserAccountReader _userAccountReader;

    public UnsuspensionUseCase(ICurrentUser currentUser, IAccountUnsuspension accountUnsuspension, IUserAccountReader userAccountReader)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(accountUnsuspension);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        _currentUser = currentUser;
        _accountUnsuspension = accountUnsuspension;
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

    // Check whether a user is eligible to unsuspend another user.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can unsuspend another user.");
        }

        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException("Only administrators can unsuspend a user accounts.");
        }
    }

    public async Task UnsuspendAsync(int userId)
    {
        await CheckEligibilityAsync();

        await _accountUnsuspension.UnsuspendAsync(userId);
    }
}