using Microsoft.EntityFrameworkCore;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace RentalPlatform.Infrastructure.Services;

public class RefreshTokenService
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenService(IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(refreshTokenRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<string> GenerateRefreshTokenAsync(int userId)
    {
        var token = GenerateToken();

        var tokenHash = HashToken(token);

        var refreshToken = RefreshToken.Create(Guid.NewGuid(), tokenHash, userId, DateTime.UtcNow);

        await _refreshTokenRepository.CreateAsync(refreshToken);

        return token;
    }

    public async Task<int?> GetTokenUserIdAsync(string token)
    {
        var refreshToken = await GetRefreshTokenAsync(token);

        return refreshToken?.UserId;
    }

    public async Task<string?> RotateRefreshTokenAsync(string token)
    {
        var currentRefreshToken = await GetRefreshTokenAsync(token);

        if (currentRefreshToken is null || currentRefreshToken.ExpiryDate <= DateTime.UtcNow)
        {
            return null;
        }

        if (currentRefreshToken.RevokedAt is not null)
        {
            await HandleRefreshTokenReuseAsync(currentRefreshToken);

            return null;
        }

        var newToken = GenerateToken();
        var newTokenHash = HashToken(newToken);

        currentRefreshToken.Revoke(newTokenHash);

        var newRefreshToken = RefreshToken.Create(currentRefreshToken.SessionId, newTokenHash, currentRefreshToken.UserId, DateTime.UtcNow);

        try
        {
            await _refreshTokenRepository.CreateAsync(newRefreshToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return null;
        }

        return newToken;
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        var refreshToken = await ValidateRefreshTokenAsync(token);

        if (refreshToken is null)
        {
            return;
        }

        refreshToken.Revoke();

        await _unitOfWork.SaveChangesAsync();
    }

    private string GenerateToken()
    {
        var randomNumber = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomNumber);
    }

    private string HashToken(string token)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(token);

        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }

    private async Task<RefreshToken?> GetRefreshTokenAsync(string token)
    {
        var tokenHash = HashToken(token);

        return await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);
    }

    private async Task<RefreshToken?> ValidateRefreshTokenAsync(string token)
    {
        var tokenHash = HashToken(token);

        var refreshToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

        if (refreshToken is null || refreshToken.ExpiryDate <= DateTime.UtcNow || refreshToken.RevokedAt is not null)
        {
            return null;
        }

        return refreshToken;
    }

    private async Task HandleRefreshTokenReuseAsync(RefreshToken refreshToken)
    {
        // Only a token revoked through rotation can trigger reuse handling
        if (refreshToken.ReplacedByTokenHash is null)
        {
            return;
        }

        var activeToken = await _refreshTokenRepository.GetActiveTokenBySessionIdAsync(refreshToken.SessionId);

        if (activeToken is null)
        {
            return;
        }

        activeToken.Revoke();

        await _unitOfWork.SaveChangesAsync();
    }
}