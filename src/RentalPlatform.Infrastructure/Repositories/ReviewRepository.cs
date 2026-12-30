using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;

namespace RentalPlatform.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public ReviewRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(ListingReview listingReview)
    {
        ArgumentNullException.ThrowIfNull(listingReview);

        _dbContext.ListingReviews.Add(listingReview);

        await _dbContext.SaveChangesAsync();
    }
}