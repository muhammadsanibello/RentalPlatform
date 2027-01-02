using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Abstractions;

public interface IRentalRequestRepository
{
    Task CreateAsync(RentalRequest rentalRequest);
    Task<bool> HasPendingRequestForListingAsync(int listingId);
    Task<IReadOnlyCollection<RentalRequest>> GetPendingRequestsForUserAsync(int userId);
    Task<RentalRequest?> GetPendingRequestForListingAsync(int listingId);
    Task<IReadOnlyCollection<RentalRequest>> GetPendingOrApprovedRequestsForUserAsync(int userId);
    Task<RentalRequest?> GetRequestAsync(int requestId);
    Task<RentalRequest?> GetUserRequestAsync(int userId, int requestId);
    Task<IReadOnlyCollection<RentalRequest>> GetPendingRequestsReadyForExpirationAsync();
    Task<int> GetNumberOfApprovedRequestsForListingAsync(int listingId);
}