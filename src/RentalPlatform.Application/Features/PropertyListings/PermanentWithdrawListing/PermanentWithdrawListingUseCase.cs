using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.PropertyListings.PermanentWithdrawListing;

public class PermanentWithdrawListingUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PermanentWithdrawListingUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IListingRepository listingRepository, IPropertyRepository propertyRepository, IRentalRequestRepository rentalRequestRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
        _rentalRequestRepository = rentalRequestRepository;
        _unitOfWork = unitOfWork;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to permanently withdraw listings.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can permanently withdraw listings.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can permanently withdraw listings.");
        }
    }

    public async Task WithdrawPermanentlyAsync(int listingId)
    {
        await CheckEligibilityAsync();

        var listing = await _listingRepository.GetListingAsync(listingId);

        if (listing is null)
        {
            throw new NotFoundException("Listing not found.");
        }

        var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

        if (property is null)
        {
            throw new InvalidOperationException("Listing references a property that could not be found.");
        }

        if (_currentUser.UserId != property.LandlordId)
        {
            throw new ForbiddenException("Only the property's owner can permanently withdraw a listing.");
        }

        if (property.AvailabilityStatus is PropertyAvailabilityStatus.Occupied)
        {
            throw new ConflictException("Listing with existing tenancy cannot withdraw permanently.");
        }

        var hasPendingRequest = await _rentalRequestRepository.HasPendingRequestForListingAsync(listing.Id);

        if (hasPendingRequest)
        {
            throw new ConflictException("Listing with pending request cannot withdraw permanently.");
        }

        listing.WithdrawPermanently();

        await _unitOfWork.SaveChangesAsync();
    }
}
