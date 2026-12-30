using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Features.Properties.CreateProperty;

public class CreatePropertyUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IPropertyRepository _propertyRepository;

    public CreatePropertyUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IPropertyRepository propertyRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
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

    // Check whether a user is eligible to create a property.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can create properties.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can create properties.");
        }
    }

    public async Task<CreatedProperty> CreatePropertyAsync(CreatePropertyDto createPropertyDto)
    {
        ArgumentNullException.ThrowIfNull(createPropertyDto);

        await CheckEligibilityAsync();

        var property = Property.Create(createPropertyDto.Name, createPropertyDto.State, createPropertyDto.City, createPropertyDto.StreetAddress, createPropertyDto.LGA, createPropertyDto.PropertyType, DateTime.UtcNow, _currentUser.UserId!.Value, null);

        await _propertyRepository.CreateAsync(property);

        return new CreatedProperty
        {
            Id = property.Id,
            Name = property.Name,
            State = property.State,
            City = property.City,
            LGA = property.LGA,
            PropertyType = property.PropertyType,
            AvailabilityStatus = property.AvailabilityStatus
        };
    }
}