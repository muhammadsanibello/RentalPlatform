using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.Exceptions;

namespace RentalPlatform.Application.Features.RentalRequests.ExpireRequests;

public class ExpireRequestsUseCase
{
    private readonly ISystemExecutionContext _systemContext;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ExpireRequestsUseCase(ISystemExecutionContext systemContext, IRentalRequestRepository rentalRequestRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(systemContext);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _systemContext = systemContext;
        _rentalRequestRepository = rentalRequestRepository;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExpireRequestsAsync()
    {
        var requests = await _rentalRequestRepository.GetPendingRequestsReadyForExpirationAsync();

        foreach (var request in requests)
        {
            var listing = await _listingRepository.GetListingAsync(request.ListingId);

            if (listing is null)
            {
                throw new InvalidOperationException("Expired request references a listing that could not be found.");
            }

            var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

            if (property is null)
            {
                throw new InvalidOperationException("Listing references a property that could not be found.");
            }

            request.Expire(DateTime.UtcNow);

            // Release the property
            property.MarkAvailable();
        }

        await _unitOfWork.SaveChangesAsync();
    }
}