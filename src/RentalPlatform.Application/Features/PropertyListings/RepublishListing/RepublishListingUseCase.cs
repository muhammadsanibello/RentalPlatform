using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.PropertyListings.RepublishListing;

public class RepublishListingUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RepublishListingUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IListingRepository listingRepository, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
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

    // Check whether a user is eligible to republish withdrawn listings.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can republish withdrawn listings.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can republish withdrawn listings.");
        }
    }

    public async Task RepublishAsync(int listingId)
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
            throw new ForbiddenException("Only the property's owner can republish a temporarily withdrawn listing.");
        }

        listing.Republish();

        await _unitOfWork.SaveChangesAsync();
    }
}
