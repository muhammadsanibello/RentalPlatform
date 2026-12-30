using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Abstractions;

public interface IReviewRepository
{
    Task CreateAsync(ListingReview listingReview);
}