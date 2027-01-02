using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.PropertyListings.GetListingDetails;

public class GetListingDetailsUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IImageRepository _imageRepository;
    private readonly IRentalRequestRepository _rentalRequestRepository;

    public GetListingDetailsUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository, IListingRepository listingRepository, IImageRepository imageRepository, IRentalRequestRepository rentalRequestRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(imageRepository);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _propertyRepository = propertyRepository;
        _listingRepository = listingRepository;
        _imageRepository = imageRepository;
        _rentalRequestRepository = rentalRequestRepository;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to retrieve a listing details.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can retrieve a listing details.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can retrieve a listing details.");
        }
    }

    public async Task<ListingDetails> GetListingDetailsAsync(int listingId)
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
            throw new ForbiddenException("Only the property`s owner can see the listing details.");
        }

        var numberOfImages = await _imageRepository.GetNumberOfImagesAsync(listing.Id);

        var hasPendingRequest = await _rentalRequestRepository.HasPendingRequestForListingAsync(listing.Id);

        var numberOfApprovedRequests = await _rentalRequestRepository.GetNumberOfApprovedRequestsForListingAsync(listing.Id);

        return new ListingDetails
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            Price = listing.Price,
            RentDuration = listing.RentDuration,
            Status = listing.Status,
            CreatedAt = DateOnly.FromDateTime(listing.CreatedAt),
            NumberOfImages = numberOfImages,
            HasPendingRequest = hasPendingRequest,
            HasActiveTenancy = property.AvailabilityStatus is PropertyAvailabilityStatus.Occupied ? true : false,
            NumberOfTenancies = numberOfApprovedRequests
        };
    }
}