using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Application.Constants;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Infrastructure.Identity;

namespace RentalPlatform.Infrastructure.Services;

public class AdminDeactivateAccountService : IAdminDeactivateAccount
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRentalRequestRepository _requestRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;

    public AdminDeactivateAccountService(UserManager<ApplicationUser> userManager, IRentalRequestRepository requestRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        ArgumentNullException.ThrowIfNull(requestRepository);

        ArgumentNullException.ThrowIfNull(listingRepository);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        _userManager = userManager;
        _requestRepository = requestRepository;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
    }

    private async Task<ApplicationUser?> GetUserAsync(int userId)
    {
        return await _userManager.FindByIdAsync(userId.ToString());
    }

    public async Task DeactivateAsync(int userId)
    {
        var user = await GetUserAsync(userId);

        if (user is null)
        {
            throw new InvalidOperationException("Failed to retrieve the current user's account.");
        }

        var userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Contains(AppRoles.Admin))
        {
            throw new ForbiddenException("Admin cannot deactivate another admin account.");
        }

        if (user.AccountType is AccountType.Tenant)
        {
            var rentalRequests = await _requestRepository.GetPendingOrApprovedRequestsForUserAsync(user.Id);

            foreach (var rentalRequest in rentalRequests)
            {
                if (rentalRequest.Status is RentalRequestStatus.Pending)
                {
                    var listing = await _listingRepository.GetListingAsync(rentalRequest.ListingId);

                    if (listing is null)
                    {
                        throw new InvalidOperationException("A rental request references a listing that could not be found.");
                    }

                    var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

                    if (property is null)
                    {
                        throw new InvalidOperationException("A listing references a property that could not be found.");
                    }

                    // Cancel the request
                    rentalRequest.Cancel(DateTime.UtcNow);

                    // Release the property
                    property.MarkAvailable();
                }
                else
                {
                    var listing = await _listingRepository.GetListingAsync(rentalRequest.ListingId);

                    if (listing is null)
                    {
                        throw new InvalidOperationException("A rental request references a listing that could not be found.");
                    }

                    var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

                    if (property is null)
                    {
                        throw new InvalidOperationException("A listing references a property that could not be found.");
                    }

                    if (property.AvailabilityStatus is PropertyAvailabilityStatus.Occupied)
                    {
                        throw new ConflictException("A user with active tenancy cannot be deactivated.");
                    }
                }
            }
        }

        if (user.AccountType is AccountType.Landlord)
        {
            var properties = await _propertyRepository.GetUserPropertiesAsync(user.Id);

            foreach (var property in properties)
            {
                if (property.AvailabilityStatus is PropertyAvailabilityStatus.Occupied)
                {
                    throw new ConflictException("A user cannot be deactivated while one of their properties has active tenancy.");
                }

                var activeListing = await _listingRepository.GetActiveListingAsync(property.Id);

                if (activeListing is not null)
                {
                    if (activeListing.Status is ListingStatus.Published)
                    {
                        var pendingRequest = await _requestRepository.GetPendingRequestForListingAsync(activeListing.Id);

                        if (pendingRequest is not null)
                        {
                            pendingRequest.Cancel(DateTime.UtcNow);

                            property.MarkAvailable();
                        }

                        activeListing.WithdrawPermanently();

                        property.SoftDelete(DateTime.UtcNow);
                    }
                    else
                    {
                        activeListing.WithdrawPermanently();

                        property.SoftDelete(DateTime.UtcNow);
                    }
                }
                else
                {
                    property.SoftDelete(DateTime.UtcNow);
                }
            }
        }

        user.Deactivate();

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Failed to update user account status.");
        }
    }
}