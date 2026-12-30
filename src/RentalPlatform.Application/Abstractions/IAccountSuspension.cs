namespace RentalPlatform.Application.Abstractions;

public interface IAccountSuspension
{
    Task SuspendAsync(int userId);
}
