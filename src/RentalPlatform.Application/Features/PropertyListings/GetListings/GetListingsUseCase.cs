using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.PropertyListings.GetListings;

public class GetListingsUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;

    public GetListingsUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository, IListingRepository listingRepository)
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

    // Check whether a user is eligible to retrieve listings.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can retrieve listings.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can retrieve listings.");
        }
    }

    public async Task<IReadOnlyCollection<ListingSummary>> GetListingsAsync()
    {
        await CheckEligibilityAsync();

        var listingsSummary = new List<ListingSummary>();

        var properties = await _propertyRepository.GetUserPropertiesAsync(_currentUser.UserId!.Value);

        foreach (var property in properties)
        {
            var listings = await _listingRepository.GetAllListingsAsync(property.Id);

            foreach (var listing in listings)
            {
                listingsSummary.Add(new ListingSummary
                {
                    Id = listing.Id,
                    Title = listing.Title,
                    Price = listing.Price,
                    RentDuration = listing.RentDuration,
                    Status = listing.Status
                });
            }
        }

        return listingsSummary;
    }
}
