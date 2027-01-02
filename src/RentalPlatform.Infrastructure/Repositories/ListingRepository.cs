using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Infrastructure.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public ListingRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(Listing listing)
    {
        ArgumentNullException.ThrowIfNull(listing);

        _dbContext.Listings.Add(listing);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> HasActiveListingAsync(int propertyId)
    {
        return await _dbContext.Listings
            .AnyAsync(l => l.PropertyId == propertyId &&
            l.Status != ListingStatus.PermanentlyWithdrawn);

    }

    public async Task<Listing?> GetListingAsync(int listingId)
    {
        return await _dbContext.Listings.FindAsync(listingId);
    }

    public async Task<Listing?> GetPendingReviewOrPublishedListingAsync(int propertyId)
    {
        return await _dbContext.Listings
            .FirstOrDefaultAsync(l => l.PropertyId == propertyId && 
            (l.Status == ListingStatus.PendingReview ||
            l.Status == ListingStatus.Published));
    }

    public async Task<Listing?> GetPublishedListingAsync(int propertyId)
    {
        return await _dbContext.Listings
            .FirstOrDefaultAsync(l => l.PropertyId == propertyId &&
            l.Status == ListingStatus.Published);
    }

    public async Task<Listing?> GetActiveListingAsync(int propertyId)
    {
        return await _dbContext.Listings
            .FirstOrDefaultAsync(l => l.PropertyId == propertyId &&
            l.Status != ListingStatus.PermanentlyWithdrawn);
    }

    public async Task<IReadOnlyCollection<Listing>> GetAllListingsAsync(int propertyId)
    {
        return await _dbContext.Listings
            .Where(l => l.PropertyId == propertyId)
            .ToListAsync();
    }
}