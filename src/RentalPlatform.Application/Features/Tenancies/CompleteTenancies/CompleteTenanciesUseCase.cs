using RentalPlatform.Application.Abstractions;

namespace RentalPlatform.Application.Features.Tenancies.CompleteTenancies;

public class CompleteTenanciesUseCase
{
    private readonly ISystemExecutionContext _systemContext;
    private readonly ITenancyRepository _tenancyRepository;
    private readonly IRentalRequestRepository _rentalRequestRepository;
    private readonly IListingRepository _listingRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteTenanciesUseCase(ISystemExecutionContext systemContext, ITenancyRepository tenancyRepository, IRentalRequestRepository rentalRequestRepository, IListingRepository listingRepository, IPropertyRepository propertyRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(systemContext);
        ArgumentNullException.ThrowIfNull(tenancyRepository);
        ArgumentNullException.ThrowIfNull(rentalRequestRepository);
        ArgumentNullException.ThrowIfNull(listingRepository);
        ArgumentNullException.ThrowIfNull(propertyRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _systemContext = systemContext;
        _tenancyRepository = tenancyRepository;
        _rentalRequestRepository = rentalRequestRepository;
        _listingRepository = listingRepository;
        _propertyRepository = propertyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CompleteTenanciesAsync()
    {
        var tenancies = await _tenancyRepository.GetActiveTenanciesReadyForCompletionAsync();

        foreach (var tenancy in tenancies)
        {
            var rentalRequest = await _rentalRequestRepository.GetRequestAsync(tenancy.RentalRequestId);

            if (rentalRequest is null)
            {
                throw new InvalidOperationException("Completed tenancy references a rental request that could not be found.");
            }

            var listing = await _listingRepository.GetListingAsync(rentalRequest.ListingId);

            if (listing is null)
            {
                throw new InvalidOperationException("Rental request references a listing that could not be found.");
            }

            var property = await _propertyRepository.GetPropertyAsync(listing.PropertyId);

            if (property is null)
            {
                throw new InvalidOperationException("Listing references a property that could not be found.");
            }

            tenancy.Complete(DateOnly.FromDateTime(DateTime.UtcNow));

            property.MarkUnavailable();
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
