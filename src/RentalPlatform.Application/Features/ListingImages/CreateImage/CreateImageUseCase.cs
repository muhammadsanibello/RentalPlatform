using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Features.ListingImages.CreateImage;

public class CreateImageUseCase
{
    private readonly IImageRepository _imageRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;

    public CreateImageUseCase(IImageRepository imageRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository, ICurrentUser currentUser, IUserAccountReader userAccountReader)
    {
        ArgumentNullException.ThrowIfNull(imageRepository);

        ArgumentNullException.ThrowIfNull(listingRepository);

        ArgumentNullException.ThrowIfNull(propertyRepository);

        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        _imageRepository = imageRepository;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to create a listing image.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can create a listing images.");
        }

        if (account.AccountType is not AccountType.Landlord)
        {
            throw new ForbiddenException("Only landlord accounts can create a listing images.");
        }
    }

    public async Task<CreatedImage> CreateImageAsync(CreateImageDto createImageDto)
    {
        ArgumentNullException.ThrowIfNull(createImageDto);

        await CheckEligibilityAsync();

        var listing = await _listingRepository.GetListingAsync(createImageDto.ListingId);

        if (listing is null)
        {
            throw new NotFoundException("Listing not found.");
        }

        var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

        if (property is null)
        {
            throw new InvalidOperationException("Listing references a property that could not be found.");
        }

        if (_currentUser.UserId != property.LandlordId)
        {
            throw new ForbiddenException("Only property's owner can create an image.");
        }

        if (listing.Status is not ListingStatus.Draft && listing.Status is not ListingStatus.Rejected && listing.Status is not ListingStatus.TemporarilyWithdrawn)
        {
            throw new ConflictException("Only Draft, Rejected, or TemporarilyWithdrawn listings can accept new images.");
        }

        if (await _imageRepository.HasMaximumImagesAsync(listing.Id))
        {
            throw new ConflictException("This listing has reached its maximum number of images.");
        }

        if (createImageDto.IsPrimary)
        {
            if (await _imageRepository.HasPrimaryImageAsync(listing.Id))
            {
                throw new ConflictException("This listing already has a primary image.");
            }
        }

        var listingImage = ListingImage.Create(createImageDto.ImageUrl, createImageDto.IsPrimary, createImageDto.DisplayOrder, DateTime.UtcNow, createImageDto.ListingId);

        await _imageRepository.CreateAsync(listingImage);

        return new CreatedImage
        {
            Id = listingImage.Id,
            ImageUrl = listingImage.ImageUrl,
            IsPrimary = listingImage.IsPrimary,
            CreatedAt = listingImage.CreatedAt
        };
    }
}