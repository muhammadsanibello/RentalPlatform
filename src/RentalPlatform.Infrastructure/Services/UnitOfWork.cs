using RentalPlatform.Application.Abstractions;
using RentalPlatform.Infrastructure.Persistence;

namespace RentalPlatform.Infrastructure.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly RentalPlatformDbContext _dbContext;

    public UnitOfWork(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}