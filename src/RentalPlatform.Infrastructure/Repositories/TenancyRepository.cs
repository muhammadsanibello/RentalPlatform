using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;
using RentalPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace RentalPlatform.Infrastructure.Repositories;

public class TenancyRepository : ITenancyRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public TenancyRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(Tenancy tenancy)
    {
        ArgumentNullException.ThrowIfNull(tenancy);

        _dbContext.Tenancies.Add(tenancy);

        await _dbContext.SaveChangesAsync();
    }

    public async Task<Tenancy?> GetTenancyAsync(int tenancyId)
    {
        return await _dbContext.Tenancies
            .FindAsync(tenancyId);
    }

    public async Task<IReadOnlyCollection<Tenancy>> GetUpcomingTenanciesReadyForActivationAsync()
    {
        return await _dbContext.Tenancies
            .Where(t => t.StartDate <= DateOnly.FromDateTime(DateTime.UtcNow) &&
            t.Status == TenancyStatus.Upcoming)
            .ToListAsync();
    }

    public async Task<IReadOnlyCollection<Tenancy>> GetActiveTenanciesReadyForCompletionAsync()
    {
        return await _dbContext.Tenancies
            .Where(t => t.EndDate <= DateOnly.FromDateTime(DateTime.UtcNow) &&
            t.Status == TenancyStatus.Active)
            .ToListAsync();
    }
}