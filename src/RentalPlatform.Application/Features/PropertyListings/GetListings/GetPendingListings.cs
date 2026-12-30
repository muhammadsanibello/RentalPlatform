using RentalPlatform.Application.Abstractions;

namespace RentalPlatform.Application.Features.PropertyListings.GetListings;

public class GetPendingListings
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;
    private readonly IListingRepository _listingRepository;

    public GetPendingListings(ICurrentUser currentUser, IUserAccountReader userAccountReader, IListingRepository listingRepository)
    {
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);
        ArgumentNullException.ThrowIfNull(listingRepository);

        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
        _listingRepository = listingRepository;
    }


}