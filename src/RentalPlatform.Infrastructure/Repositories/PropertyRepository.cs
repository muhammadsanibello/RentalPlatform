using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;

namespace RentalPlatform.Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public PropertyRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(Property property)
    {
        ArgumentNullException.ThrowIfNull(property);

        _dbContext.Properties.Add(property);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<Property?> GetUserPropertyAsync(int userId, int propertyId)
    {
        return await _dbContext.Properties
            .FirstOrDefaultAsync(p => p.LandlordId == userId &&
            p.Id == propertyId &&
            p.DeletedAt == null);
    }

    public async Task<Property?> GetPropertyAsync(int propertyId)
    {
        return await _dbContext.Properties
            .FirstOrDefaultAsync(p => p.Id == propertyId &&
            p.DeletedAt == null);
    }

    public async Task<IReadOnlyCollection<Property>> GetUserPropertiesAsync(int userId)
    {
        return await _dbContext.Properties
            .Where(p => p.LandlordId == userId &&
            p.DeletedAt == null)
            .ToListAsync();
    }
}