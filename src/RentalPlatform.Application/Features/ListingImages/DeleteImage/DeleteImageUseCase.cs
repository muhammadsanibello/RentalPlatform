using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.ListingImages.DeleteImage;

public class DeleteImageUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IImageRepository _imageRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;

    public DeleteImageUseCase(ICurrentUser currentUser, IUserAccountReader userAccountReader, IImageRepository imageRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(imageRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _imageRepository = imageRepository;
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

    // Check whether a user is eligible to delete a listing image.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can delete a listing image.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can delete a listing image.");
        }
    }

    public async Task DeleteImageAsync(int imageId)
    {
        await CheckEligibilityAsync();

        var image = await _imageRepository.GetImageAsync(imageId);

        if (image is null)
        {
            throw new NotFoundException("Listing image not found.");
        }

        var listing = await _listingRepository.GetListingAsync(image.ListingId);

        if (listing is null)
        {
            throw new InvalidOperationException("Image references a listing that could not be found.");
        }

        var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

        if (property is null)
        {
            throw new InvalidOperationException("Listing references a property that could not be found.");
        }

        if (_currentUser.UserId != property.LandlordId)
        {
            throw new ForbiddenException("Only the property's owner can delete an image.");
        }
        
        if (listing.Status is not ListingStatus.Draft && listing.Status is not ListingStatus.Rejected && listing.Status is not ListingStatus.TemporarilyWithdrawn)
        {
            throw new ConflictException("Image can only be deleted from Draft, Rejected, or Temporarily withdrawn listings.");
        }

        await _imageRepository.DeleteAsync(image);
    }
}