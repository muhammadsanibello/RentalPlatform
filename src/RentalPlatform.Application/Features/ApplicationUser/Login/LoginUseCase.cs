using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;

namespace RentalPlatform.Application.Features.ApplicationUser.Login;

public class LoginUseCase
{
    private readonly ILoginAccountService _loginAccountService;

    public LoginUseCase(ILoginAccountService loginAccountService)
    {
        ArgumentNullException.ThrowIfNull(loginAccountService);

        _loginAccountService = loginAccountService;
    }

    public Task<AuthenticationResponse> LoginUserAsync(LoginRequest loginRequest)
    {
        ArgumentNullException.ThrowIfNull(loginRequest);

        return _loginAccountService.LoginUserAsync(loginRequest);
    }

    public Task<AuthenticationResponse> RefreshAccessTokenAsync(string refreshToken)
    {
        return _loginAccountService.RefreshAccessTokenAsync(refreshToken);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        await _loginAccountService.LogoutAsync(refreshToken);
    }
}