using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Abstractions;

public interface IRefreshTokenRepository
{
    Task CreateAsync(RefreshToken refreshToken);
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
    Task<RefreshToken?> GetActiveTokenBySessionIdAsync(Guid sessionId);
}
