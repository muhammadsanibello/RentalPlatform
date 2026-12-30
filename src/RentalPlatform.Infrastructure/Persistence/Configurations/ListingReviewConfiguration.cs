using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Infrastructure.Persistence.Configurations;

public class ListingReviewConfiguration : IEntityTypeConfiguration<ListingReview>
{
    public void Configure(EntityTypeBuilder<ListingReview> builder)
    {
        builder.ToTable("ListingReviews");

        builder.HasKey(lr => lr.Id);

        builder.Property(lr => lr.Comment)
            .HasMaxLength(256);
    }
}