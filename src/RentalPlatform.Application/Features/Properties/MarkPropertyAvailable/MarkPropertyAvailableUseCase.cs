using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.Properties.MarkPropertyAvailable;

public class MarkPropertyAvailableUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkPropertyAvailableUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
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

    // Check whether a user is eligible to marked property as available.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can mark a property as available.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can mark a property as available.");
        }
    }

    public async Task MarkPropertyAvailableAsync(int propertyId)
    {
        await CheckEligibilityAsync();

        var property = await _propertyRepository.GetPropertyAsync(propertyId);

        if (property is null)
        {
            throw new NotFoundException("Property not found.");
        }

        if (_currentUser.UserId != property.LandlordId)
        {
            throw new ForbiddenException("Only the property's owner can mark a property as available.");
        }

        if (property.AvailabilityStatus is not PropertyAvailabilityStatus.Unavailable)
        {
            throw new ConflictException("Only unavailable property can be marked as available by its owner.");
        }

        property.MarkAvailable();

        await _unitOfWork.SaveChangesAsync();
    }
}