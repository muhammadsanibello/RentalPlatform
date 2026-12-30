using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Infrastructure.Persistence.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("Properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .HasMaxLength(50);

        builder.Property(p => p.State)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.City)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.StreetAddress)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.LGA)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasMany(p => p.ChildProperties)
            .WithOne(cp => cp.ParentProperty)
            .HasForeignKey(cp => cp.ParentPropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Listings)
            .WithOne(l => l.Property)
            .HasForeignKey(l => l.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}