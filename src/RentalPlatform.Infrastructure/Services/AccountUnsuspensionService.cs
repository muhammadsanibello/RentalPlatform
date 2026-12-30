using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Infrastructure.Identity;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Application.Constants;

namespace RentalPlatform.Infrastructure.Services;

public class AccountUnsuspensionService : IAccountUnsuspension
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;

    public AccountUnsuspensionService(UserManager<ApplicationUser> userManager, IPropertyRepository propertyRepository, IListingRepository listingRepository)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        ArgumentNullException.ThrowIfNull(listingRepository);

        _userManager = userManager;
        _propertyRepository = propertyRepository;
        _listingRepository = listingRepository;
    }

    private Task<ApplicationUser?> GetUserAsync(int userId)
    {
        return _userManager.FindByIdAsync(userId.ToString());
    }

    public async Task UnsuspendAsync(int userId)
    {
        var user = await GetUserAsync(userId);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        if (user.AccountStatus is not AccountStatus.Suspended)
        {
            throw new ConflictException("Only suspended accounts can be unsuspended.");
        }

        var userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Contains(AppRoles.Admin))
        {
            throw new ForbiddenException("Admin cannot unsuspend another admin account.");
        }

        if (user.AccountType is AccountType.Landlord)
        {
            var userProperties = await _propertyRepository.GetUserPropertiesAsync(user.Id);

            foreach (var userProperty in userProperties)
            {
                var publishedListing = await _listingRepository.GetPublishedListingAsync(userProperty.Id);

                if (publishedListing is not null)
                {
                    userProperty.RestoreAvailabilityAfterSuspension();
                }
            }
        }

        user.Unsuspend();

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Failed to update user account status.");
        }
    }
}