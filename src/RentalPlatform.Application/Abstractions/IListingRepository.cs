using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Abstractions;

public interface IListingRepository
{
    Task CreateAsync(Listing listing);
    Task<bool> HasActiveListingAsync(int propertyId);
    Task<Listing?> GetListingAsync(int listingId);
    Task<Listing?> GetPendingReviewOrPublishedListingAsync(int propertyId);
    Task<Listing?> GetPublishedListingAsync(int propertyId);
    Task<Listing?> GetActiveListingAsync(int propertyId);
    Task<IReadOnlyCollection<Listing>> GetAllListingsAsync(int propertyId);
}
