using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.ApplicationUser.Deactivation;

public class SelfAccountDeactivationUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly ISelfAccountDeactivation _accountDeactivation;

    public SelfAccountDeactivationUseCase(ICurrentUser currentUser, ISelfAccountDeactivation accountDeactivation, IUserAccountReader userAccountReader)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        ArgumentNullException.ThrowIfNull(accountDeactivation);

        _currentUser = currentUser;
        _accountDeactivation = accountDeactivation;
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

    // Check whether a user is eligible to deactivate his/her account.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can deactivate their accounts.");
        }

        if (_currentUser.IsAdmin)
        {
            throw new ForbiddenException("Admin cannot perform self deactivation.");
        }
    }

    public async Task DeactivateAsync()
    {
        await CheckEligibilityAsync();

        await _accountDeactivation.DeactivateAsync(_currentUser.UserId!.Value);
    }
}