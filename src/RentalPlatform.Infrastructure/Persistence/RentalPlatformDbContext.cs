using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RentalPlatform.Infrastructure.Identity;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence.Extensions;

namespace RentalPlatform.Infrastructure.Persistence;

public class RentalPlatformDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public RentalPlatformDbContext(DbContextOptions<RentalPlatformDbContext> options) : base(options) { }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingImage> ListingImages => Set<ListingImage>();
    public DbSet<ListingReview> ListingReviews => Set<ListingReview>();
    public DbSet<RentalRequest> RentalRequests => Set<RentalRequest>();
    public DbSet<Tenancy> Tenancies => Set<Tenancy>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureIdentityTables();

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}