using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Infrastructure.Persistence.Configurations;

public class ListingImageConfiguration : IEntityTypeConfiguration<ListingImage>
{
    public void Configure(EntityTypeBuilder<ListingImage> builder)
    {
        builder.ToTable("ListingImages");

        builder.HasKey(li => li.Id);

        builder.Property(li => li.ImageUrl)
            .HasMaxLength(500)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(li => li.ListingId)
            .IsUnique()
            .HasFilter($"[IsPrimary] = 1");

        builder.HasIndex(li => new { li.ListingId, li.DisplayOrder })
            .IsUnique();
    }
}