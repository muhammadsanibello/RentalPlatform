using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Features.ListingReviews.CreateReview;

public class CreateReviewUseCase
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IListingRepository _listingRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;

    public CreateReviewUseCase(IReviewRepository reviewRepository, IListingRepository listingRepository, ICurrentUser currentUser, IUserAccountReader userAccountReader)
    {
        ArgumentNullException.ThrowIfNull(reviewRepository);

        ArgumentNullException.ThrowIfNull(listingRepository);

        ArgumentNullException.ThrowIfNull(currentUser);

        ArgumentNullException.ThrowIfNull(userAccountReader);

        _reviewRepository = reviewRepository;
        _listingRepository = listingRepository;
        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
    }

    private Task<UserAccountInfo?> GetUserAccountInfoAsync()
    {
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthenticatedException("The user is not authenticated.");
        }

        return _userAccountReader.GetUserAccountInfoAsync(_currentUser.UserId!.Value);
    }

    // Check whether a user is eligible to perform a listing review.
    private async Task CheckEligibilityAsync()
    {
        UserAccountInfo? account = await GetUserAccountInfoAsync();

        if (account is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        if (account.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can perform a listing review.");
        }

        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException("Only administrators can perform a listing review.");
        }
    }

    public async Task<CreatedReview> CreateReviewAsync(CreateReviewDto createReviewDto)
    {
        ArgumentNullException.ThrowIfNull(createReviewDto);

        await CheckEligibilityAsync();

        var listing = await _listingRepository.GetListingAsync(createReviewDto.ListingId);

        if (listing is null)
        {
            throw new NotFoundException("Listing not found.");
        }

        if (listing.Status is not ListingStatus.PendingReview)
        {
            throw new ConflictException("Only pending review listings can be reviewed.");
        }

        var listingReview = ListingReview.Create(createReviewDto.Decision, createReviewDto.Comment, DateTime.UtcNow, createReviewDto.ListingId, _currentUser.UserId!.Value);

        if (listingReview.Decision is ReviewDecision.Approved)
        {
            listing.Publish();
        }

        if (listingReview.Decision is ReviewDecision.Rejected)
        {
            listing.Reject();
        }

        await _reviewRepository.CreateAsync(listingReview);

        return new CreatedReview
        {
            Id = listingReview.Id,
            Decision = listingReview.Decision,
            Comment = listingReview.Comment,
            ReviewedAt = listingReview.ReviewedAt,
            ListingId = listingReview.ListingId
        };
    }
}