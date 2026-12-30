namespace RentalPlatform.Application.Abstractions;

public interface IAdminDeactivateAccount
{
    Task DeactivateAsync(int userId);
}