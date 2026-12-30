using RentalPlatform.Domain.Entities;
using static System.Net.Mime.MediaTypeNames;

namespace RentalPlatform.Application.Abstractions;

public interface IImageRepository
{
    Task CreateAsync(ListingImage listingImage);
    Task<bool> HasMaximumImagesAsync(int listingId);
    Task<bool> HasPrimaryImageAsync(int listingId);
    Task<ListingImage?> GetImageAsync(int imageId);
    Task DeleteAsync(ListingImage image);
}
