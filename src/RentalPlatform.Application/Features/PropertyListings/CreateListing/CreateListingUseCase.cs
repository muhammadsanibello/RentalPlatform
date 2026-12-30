using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.PropertyListings.CreateListing;

public class CreateListingUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;

    public CreateListingUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository, IListingRepository listingRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        ArgumentNullException.ThrowIfNull(listingRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _propertyRepository = propertyRepository;
        _listingRepository = listingRepository;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to create a listing.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can create listings.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can create listings.");
        }
    }

    public async Task<CreatedListing> CreateListingAsync(CreateListingDto createListingDto)
    {
        ArgumentNullException.ThrowIfNull(createListingDto);

        await CheckEligibilityAsync();

        var userProperty = await _propertyRepository.GetUserPropertyAsync(_currentUser.UserId!.Value, createListingDto.PropertyId);

        if (userProperty is null)
        {
            throw new NotFoundException("Property not found.");
        }

        if (userProperty.AvailabilityStatus is not PropertyAvailabilityStatus.Available)
        {
            throw new ConflictException("Only available properties can be listed.");
        }

        var hasActiveListing = await _listingRepository.HasActiveListingAsync(userProperty.Id);

        if (hasActiveListing)
        {
            throw new ConflictException("This property already has an active listing.");
        }

        var listing = Listing.Create(createListingDto.Title, createListingDto.Description, createListingDto.Price, createListingDto.RentDuration, DateTime.UtcNow, createListingDto.PropertyId);

        await _listingRepository.CreateAsync(listing);

        return new CreatedListing
        {
            Id = listing.Id,
            Title = listing.Title,
            Price = listing.Price,
            RentDuration = listing.RentDuration,
            Status = listing.Status,
            CreatedAt = listing.CreatedAt
        };
    }
}