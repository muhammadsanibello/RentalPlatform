using RentalPlatform.Domain.Exceptions;

namespace RentalPlatform.Domain.Entities;

public class RefreshToken
{
    public int Id { get; private set; }
    public Guid SessionId { get; private set; }
    public string TokenHash { get; private set; }
    public int UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiryDate { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? ReplacedByTokenHash { get; private set; }

    public void Revoke(string? replacedByTokenHash = null)
    {
        if (RevokedAt is not null)
        {
            throw new DomainConflictException("Refresh token has already been revoked.");
        }

        if (replacedByTokenHash is not null && string.IsNullOrWhiteSpace(replacedByTokenHash))
        {
            throw new DomainValidationException("Replacement token hash cannot be empty.");
        }

        RevokedAt = DateTime.UtcNow;
        ReplacedByTokenHash = replacedByTokenHash;
    }

    private RefreshToken() { }

    private RefreshToken(Guid sessionId, string tokenHash, int userId, DateTime createdAt)
    {
        if (sessionId == Guid.Empty)
        {
            throw new DomainValidationException("Session ID must be specified.");
        }

        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new DomainValidationException("Token hash is required.");
        }

        if (userId <= 0)
        {
            throw new DomainValidationException("User Id must be greater than zero.");
        }

        if (createdAt == default)
        {
            throw new DomainValidationException("Creation date must be specified.");
        }

        SessionId = sessionId;
        TokenHash = tokenHash;
        UserId = userId;
        CreatedAt = createdAt;
        ExpiryDate = CreatedAt.AddDays(7);
    }

    public static RefreshToken Create(Guid sessionId, string tokenHash, int userId, DateTime createdAt)
    {
        return new RefreshToken(sessionId, tokenHash, userId, createdAt);
    }
}
