using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;

namespace RentalPlatform.Infrastructure.Repositories;

public class ImageRepository : IImageRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public ImageRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(ListingImage listingImage)
    {
        ArgumentNullException.ThrowIfNull(listingImage);

        _dbContext.ListingImages.Add(listingImage);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> HasMaximumImagesAsync(int listingId)
    {
        return await _dbContext.ListingImages
            .CountAsync(i => i.ListingId == listingId) >= 5;
    }

    public async Task<bool> HasPrimaryImageAsync(int listingId)
    {
        return await _dbContext.ListingImages
            .AnyAsync(i => i.ListingId == listingId && i.IsPrimary);
    }

    public async Task<ListingImage?> GetImageAsync(int imageId)
    {
        return await _dbContext.ListingImages
            .FindAsync(imageId);
    }

    public async Task DeleteAsync(ListingImage image)
    {
        _dbContext.ListingImages.Remove(image);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<int> GetNumberOfImagesAsync(int listingId)
    {
        return await _dbContext.ListingImages
            .CountAsync(i => i.ListingId == listingId);
    }
}