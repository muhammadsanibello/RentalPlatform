using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.Tenancies.TerminateTenancy;

public class TerminateTenancyUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly ITenancyRepository _tenancyRepository;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TerminateTenancyUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, ITenancyRepository tenancyRepository, IRentalRequestRepository rentalRequestRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(tenancyRepository);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _tenancyRepository = tenancyRepository;
        _rentalRequestRepository = rentalRequestRepository;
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

    // Check whether a user is eligible to terminate a tenancy.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can terminate a tenancy.");
        }

        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException("Only admin accounts can terminate a tenancy.");
        }
    }

    public async Task TerminateTenancyAsync(int tenancyId)
    {
        await CheckEligibilityAsync();

        var tenancy = await _tenancyRepository.GetTenancyAsync(tenancyId);

        if (tenancy is null)
        {
            throw new NotFoundException("Tenancy not found.");
        }

        var rentalRequest = await _rentalRequestRepository.GetRequestAsync(tenancy.RentalRequestId);

        if (rentalRequest is null)
        {
            throw new InvalidOperationException("Tenancy references a rental request that could not be found.");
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

        tenancy.Terminate(DateTime.UtcNow);

        property.MarkUnavailable();

        await _unitOfWork.SaveChangesAsync();
    }
}