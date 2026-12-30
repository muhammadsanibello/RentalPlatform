using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.RentalRequests.WithdrawRequest;

public class WithdrawRequestUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;

    public WithdrawRequestUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IRentalRequestRepository rentalRequestRepository, IUnitOfWork unitOfWork, IListingRepository listingRepository, IPropertyRepository propertyRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _rentalRequestRepository = rentalRequestRepository;
        _unitOfWork = unitOfWork;
        _listingRepository = listingRepository;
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

    // Check whether a user is eligible to withdraw a rental request.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can withdraw a rental request.");
        }

        if (account.AccountType is not AccountType.Tenant)
        {
            throw new ForbiddenException("Only tenant accounts can withdraw a rental request.");
        }
    }

    public async Task WithdrawRequestAsync(int rentalRequestId)
    {
        await CheckEligibilityAsync();

        var rentalRequest = await _rentalRequestRepository.GetUserRequestAsync(_currentUser.UserId!.Value, rentalRequestId);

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

        rentalRequest.Withdraw(DateTime.UtcNow);

        property.MarkAvailable();

        await _unitOfWork.SaveChangesAsync();
    }
}