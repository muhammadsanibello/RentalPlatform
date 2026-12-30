using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Infrastructure.Persistence.Configurations;

public class RentalRequestConfiguration : IEntityTypeConfiguration<RentalRequest>
{
    public void Configure(EntityTypeBuilder<RentalRequest> builder)
    {
        builder.ToTable("RentalRequests");

        builder.HasKey(rr => rr.Id);

        builder.HasIndex(rr => rr.ListingId)
            .IsUnique()
            .HasFilter($"[Status] = {(int)RentalRequestStatus.Pending}");

        builder.HasOne(rr => rr.Tenancy)
            .WithOne(t => t.RentalRequest)
            .HasForeignKey<Tenancy>(t => t.RentalRequestId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}