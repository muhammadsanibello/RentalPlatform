namespace RentalPlatform.Application.Abstractions;

public interface IExistingUser
{
    Task<bool> CheckExistingUserAsync(string email);
}
