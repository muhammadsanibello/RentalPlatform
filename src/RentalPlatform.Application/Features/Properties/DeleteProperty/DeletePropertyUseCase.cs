using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.Properties.DeleteProperty;

public class DeletePropertyUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePropertyUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository, IListingRepository listingRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _propertyRepository = propertyRepository;
        _listingRepository = listingRepository;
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

    // Check whether a user is eligible to delete a property.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can delete properties.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can delete properties.");
        }
    }

    public async Task DeletePropertyAsync(int propertyId)
    {
        await CheckEligibilityAsync();

        var property = await _propertyRepository.GetUserPropertyAsync(_currentUser.UserId!.Value, propertyId);

        if (property is null)
        {
            throw new NotFoundException("Property not found.");
        }

        var activeListing = await _listingRepository.GetActiveListingAsync(property.Id);

        if (activeListing is not null)
        {
            throw new ConflictException("A property with active listing cannot be deleted.");
        }

        property.SoftDelete(DateTime.UtcNow);

        await _unitOfWork.SaveChangesAsync();
    }
}