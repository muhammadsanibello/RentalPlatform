using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Infrastructure.Persistence.Configurations;

public class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("Listings");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Title)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(l => l.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(l => l.PropertyId)
            .IsUnique()
            .HasFilter($"[Status] <> {(int)ListingStatus.PermanentlyWithdrawn}");

        builder.HasMany(l => l.Images)
            .WithOne(li => li.Listing)
            .HasForeignKey(li => li.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.Reviews)
            .WithOne(lr => lr.Listing)
            .HasForeignKey(lr => lr.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.RentalRequests)
            .WithOne(rr => rr.Listing)
            .HasForeignKey(rr => rr.ListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}