using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.PropertyListings.SendForReview;

public class SendForReviewUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SendForReviewUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IListingRepository listingRepository, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork)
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

    // Check whether a user is eligible to send a listing for review.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can send a listing for review.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can send a listing for review.");
        }
    }

    public async Task SendForReviewAsync(int listingId)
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
            throw new ForbiddenException("Only the property's owner can send a listing for review.");
        }

        listing.SendForReview();

        await _unitOfWork.SaveChangesAsync();
    }
}