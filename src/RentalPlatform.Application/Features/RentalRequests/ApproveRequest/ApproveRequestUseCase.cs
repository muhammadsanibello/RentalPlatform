using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.RentalRequests.ApproveRequest;

public class ApproveRequestUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ITenancyRepository _tenancyRepository;

    public ApproveRequestUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IRentalRequestRepository rentalRequestRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository, ITenancyRepository tenancyRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(tenancyRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _rentalRequestRepository = rentalRequestRepository;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
        _tenancyRepository = tenancyRepository;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to approve a rental request.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can approve a rental request.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can approve a rental request.");
        }
    }

    public async Task<CreatedTenancy> ApproveRequestAsync(int rentalRequestId, CreateTenancy createTenancy)
    {
        ArgumentNullException.ThrowIfNull(createTenancy);

        await CheckEligibilityAsync();

        var rentalRequest = await _rentalRequestRepository.GetRequestAsync(rentalRequestId);

        if (rentalRequest is null)
        {
            throw new NotFoundException("Rental request not found.");
        }

        var listing = await _listingRepository.GetListingAsync(rentalRequest.ListingId);

        if (listing is null)
        {
            throw new InvalidOperationException("Rental request references a listing that could not be found.");
        }

        var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

        if (property is null)
        {
            throw new InvalidOperationException("Listing references a property that could not be found.");
        }

        if (_currentUser.UserId != property.LandlordId)
        {
            throw new ForbiddenException("Only the property's owner can approve a rental request.");
        }

        if (createTenancy.StartDate < DateOnly.FromDateTime(rentalRequest.SubmittedAt))
        {
            throw new ConflictException("Tenancy cannot start before its rental request was submitted.");
        }

        rentalRequest.Approve(DateTime.UtcNow);

        property.Occupy();

        var tenancy = Tenancy.Create(rentalRequest.Id, createTenancy.StartDate, createTenancy.RentalAmount, listing.RentDuration);

        await _tenancyRepository.CreateAsync(tenancy);

        return new CreatedTenancy
        {
            RentalRequestId = tenancy.RentalRequestId,
            StartDate = tenancy.StartDate,
            EndDate = tenancy.EndDate,
            RentalAmount = tenancy.RentalAmount,
            Duration = tenancy.Duration,
            Status = tenancy.Status,
        };
    }
}