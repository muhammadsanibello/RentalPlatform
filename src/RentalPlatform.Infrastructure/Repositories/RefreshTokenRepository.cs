using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using RentalPlatform.Infrastructure.Persistence;

namespace RentalPlatform.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly RentalPlatformDbContext _dbContext;

    public RefreshTokenRepository(RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        _dbContext = dbContext;
    }

    public async Task CreateAsync(RefreshToken refreshToken)
    {
        ArgumentNullException.ThrowIfNull(refreshToken);

        _dbContext.RefreshTokens.Add(refreshToken);

        await _dbContext.SaveChangesAsync();
    }

    public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
    {
        return _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
    }

    public Task<RefreshToken?> GetActiveTokenBySessionIdAsync(Guid sessionId)
    {
        return _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.SessionId == sessionId &&
            rt.RevokedAt == null);
    }
}