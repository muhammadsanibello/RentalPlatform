namespace RentalPlatform.Application.Abstractions;

public interface ISelfAccountDeactivation
{
    Task DeactivateAsync(int userId);
}