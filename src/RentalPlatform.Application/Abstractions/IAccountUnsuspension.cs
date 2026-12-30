namespace RentalPlatform.Application.Abstractions;

public interface IAccountUnsuspension
{
    Task UnsuspendAsync(int userId);
}