using RentalPlatform.Application.DTOs;

namespace RentalPlatform.Application.Abstractions;

public interface ILoginAccountService
{
    Task<AuthenticationResponse> LoginUserAsync(LoginRequest loginAccountInfo);
    Task<AuthenticationResponse> RefreshAccessTokenAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}