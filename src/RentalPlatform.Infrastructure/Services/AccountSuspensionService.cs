using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Infrastructure.Identity;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Application.Constants;

namespace RentalPlatform.Infrastructure.Services;

public class AccountSuspensionService : IAccountSuspension
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;

    public AccountSuspensionService(UserManager<ApplicationUser> userManager, IRentalRequestRepository rentalRequestRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        ArgumentNullException.ThrowIfNull(rentalRequestRepository);

        ArgumentNullException.ThrowIfNull(listingRepository);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        _userManager = userManager;
        _rentalRequestRepository = rentalRequestRepository;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
    }

    private Task<ApplicationUser?> GetUserAsync(int userId)
    {
        return _userManager.FindByIdAsync(userId.ToString());
    }

    public async Task SuspendAsync(int userId)
    {
        var user = await GetUserAsync(userId);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        if (user.AccountStatus is not AccountStatus.Active)
        {
            throw new ConflictException("Only active accounts can be suspended.");
        }

        var userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Contains(AppRoles.Admin))
        {
            throw new ForbiddenException("Admin cannot suspend another admin account.");
        }
        
        if (user.AccountType is AccountType.Tenant)
        {
            var userPendingRequests = await _rentalRequestRepository.GetPendingRequestsForUserAsync(user.Id);

            foreach (var pendingRequest in userPendingRequests)
            {
                var listing = await _listingRepository.GetListingAsync(pendingRequest.ListingId);

                if (listing is null)
                {
                    throw new InvalidOperationException("A rental request references a listing that could not be found.");
                }

                var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

                if (property is null)
                {
                    throw new InvalidOperationException("A listing references a property that could not be found.");
                }

                pendingRequest.Cancel(DateTime.UtcNow);
                    
                // Release the property.
                property.MarkAvailable();
            }
        }

        if (user.AccountType is AccountType.Landlord)
        {
            var userProperties = await _propertyRepository.GetUserPropertiesAsync(user.Id);

            foreach (var userProperty in userProperties)
            {
                var listing = await _listingRepository.GetPendingReviewOrPublishedListingAsync(userProperty.Id);

                if (listing is not null)
                {
                    if (listing.Status is ListingStatus.PendingReview)
                    {
                        // Revert the listing back to draft.
                        listing.Draft();
                    }
                    else
                    {
                        var pendingRequest = await _rentalRequestRepository.GetPendingRequestForListingAsync(listing.Id);

                        if (pendingRequest is null)
                        {
                            if (userProperty.AvailabilityStatus is PropertyAvailabilityStatus.Available)
                            {
                                // Mark property unavailable.
                                userProperty.MarkUnavailableDueToSuspension();
                            }
                        }
                        else
                        {
                            // Cancel the request
                            pendingRequest.Cancel(DateTime.UtcNow);

                            // Release the property
                            userProperty.MarkAvailable();

                            // Mark property unavailable
                            userProperty.MarkUnavailableDueToSuspension();
                        }

                    }
                }
            }
        }

        user.Suspend();

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Failed to update user account status.");
        }
    }
}