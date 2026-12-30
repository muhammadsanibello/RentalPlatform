using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Features.RentalRequests.CreateRequest;

public class CreateRequestUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IListingRepository _listingRepository;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IPropertyRepository _propertyRepository;

    public CreateRequestUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IListingRepository listingRepository, IRentalRequestRepository rentalRequestRepository, IPropertyRepository propertyRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        ArgumentNullException.ThrowIfNull(listingRepository);

        ArgumentNullException.ThrowIfNull(rentalRequestRepository);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _listingRepository = listingRepository;
        _rentalRequestRepository = rentalRequestRepository;
        _propertyRepository = propertyRepository;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to create a request.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can create rental requests.");
        }

        if (account.AccountType is not AccountType.Tenant)
        {
            throw new ForbiddenException("Only tenant accounts can create rental request.");
        }
    }
    public async Task<CreatedRentalRequest> CreateRequestAsync(CreateRentalRequest createRentalRequest)
    {
        ArgumentNullException.ThrowIfNull(createRentalRequest);

        await CheckEligibilityAsync();

        var listing = await _listingRepository.GetListingAsync(createRentalRequest.ListingId);

        if (listing is null)
        {
            throw new NotFoundException("Listing not found.");
        }

        if (listing.Status is not ListingStatus.Published)
        {
            throw new ConflictException("Only published listings can accept rental request.");
        }

        var hasPendingRequest = await _rentalRequestRepository.HasPendingRequestForListingAsync(listing.Id);

        if (hasPendingRequest)
        {
            throw new ConflictException("This listing already has a pending request.");
        }

        var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

        if (property is null)
        {
            throw new InvalidOperationException("Listing references a property that could not found.");
        }

        if (property.AvailabilityStatus is not PropertyAvailabilityStatus.Available)
        {
            throw new ConflictException("Only available properties can accept rental request.");
        }

        // Temporarily hold a property to prevent new request during the current request lifetime
        property.Hold();

        var rentalRequest = RentalRequest.Create(_currentUser.UserId!.Value, createRentalRequest.ListingId, DateTime.UtcNow);

        await _rentalRequestRepository.CreateAsync(rentalRequest);

        return new CreatedRentalRequest
        {
            Id = rentalRequest.Id,
            SubmittedAt = rentalRequest.SubmittedAt,
            Status = rentalRequest.Status,
            ExpiresAt = rentalRequest.ExpiresAt,
            ListingId = rentalRequest.ListingId,
        };
    }
}