namespace RentalPlatform.Application.Abstractions;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    int? UserId { get; }
    bool IsAdmin { get; }
}