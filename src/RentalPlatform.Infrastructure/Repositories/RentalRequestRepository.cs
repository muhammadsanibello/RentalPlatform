using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Infrastructure.Repositories;

public class RentalRequestRepository : IRentalRequestRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public RentalRequestRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(RentalRequest rentalRequest)
    {
        ArgumentNullException.ThrowIfNull(rentalRequest);

        _dbContext.RentalRequests.Add(rentalRequest);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> HasPendingRequestForListingAsync(int listingId)
    {
        return await _dbContext.RentalRequests
            .AnyAsync(r => r.ListingId == listingId &&
            r.Status == RentalRequestStatus.Pending);
    }

    public async Task<IReadOnlyCollection<RentalRequest>> GetPendingRequestsForUserAsync(int userId)
    {
        return await _dbContext.RentalRequests
            .Where(r => r.TenantId == userId &&
            r.Status == RentalRequestStatus.Pending)
            .ToListAsync();
    }

    public async Task<RentalRequest?> GetPendingRequestForListingAsync(int listingId)
    {
        return await _dbContext.RentalRequests
            .FirstOrDefaultAsync(r => r.ListingId == listingId &&
            r.Status == RentalRequestStatus.Pending);
    }

    public async Task<IReadOnlyCollection<RentalRequest>> GetPendingOrApprovedRequestsForUserAsync(int userId)
    {
        return await _dbContext.RentalRequests
            .Where(r => r.TenantId == userId &&
            (r.Status == RentalRequestStatus.Pending ||
            r.Status == RentalRequestStatus.Approved))
            .ToListAsync();
    }

    public async Task<RentalRequest?> GetRequestAsync(int requestId)
    {
        return await _dbContext.RentalRequests
            .FindAsync(requestId);
    }

    public async Task<RentalRequest?> GetUserRequestAsync(int userId, int requestId)
    {
        return await _dbContext.RentalRequests
            .FirstOrDefaultAsync(r => r.TenantId == userId &&
            r.Id == requestId);
    }

    public async Task<IReadOnlyCollection<RentalRequest>> GetPendingRequestsReadyForExpirationAsync()
    {
        return await _dbContext.RentalRequests
            .Where(r => r.ExpiresAt <= DateTime.UtcNow &&
            r.Status == RentalRequestStatus.Pending)
            .ToListAsync();
    }

    public async Task<int> GetNumberOfApprovedRequestsForListingAsync(int listingId)
    {
        return await _dbContext.RentalRequests
            .CountAsync(r => r.ListingId == listingId &&
            r.Status == RentalRequestStatus.Approved);
    }
}