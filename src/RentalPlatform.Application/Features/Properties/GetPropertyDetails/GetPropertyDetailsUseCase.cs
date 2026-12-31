using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.Properties.GetPropertyDetails;

public class GetPropertyDetailsUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;

    public GetPropertyDetailsUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository, IListingRepository listingRepository)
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

    // Check whether a user is eligible to retrieve a property details.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can retrieve a property details.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can retrieve a property details.");
        }
    }

    public async Task<PropertyDetails> GetPropertyDetailsAsync(int propertyId)
    {
        await CheckEligibilityAsync();

        var property = await _propertyRepository.GetUserPropertyAsync(_currentUser.UserId!.Value, propertyId);

        if (property is null)
        {
            throw new NotFoundException("Property not found.");
        }

        var hasActiveListing = await _listingRepository.HasActiveListingAsync(property.Id);

        return new PropertyDetails
        {
            Id = propertyId,
            Name = property.Name,
            State = property.State,
            City = property.City,
            LGA = property.LGA,
            StreetAddress = property.StreetAddress,
            PropertyType = property.PropertyType,
            AvailabilityStatus = property.AvailabilityStatus,
            CreatedAt = DateOnly.FromDateTime(property.CreatedAt),
            HasActiveListing = hasActiveListing
        };
    }
}