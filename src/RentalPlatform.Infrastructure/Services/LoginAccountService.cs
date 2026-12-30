using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Infrastructure.Identity;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Infrastructure.Services;

public class LoginAccountService : ILoginAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenService _jwtTokenService;
    private readonly RefreshTokenService _refreshTokenService;

    public LoginAccountService(UserManager<ApplicationUser> userManager, JwtTokenService jwtTokenService, RefreshTokenService refreshTokenService)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        ArgumentNullException.ThrowIfNull(jwtTokenService);

        ArgumentNullException.ThrowIfNull(refreshTokenService);

        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<AuthenticationResponse> LoginUserAsync(LoginRequest loginRequest)
    {
        ArgumentNullException.ThrowIfNull(loginRequest);

        var user = await _userManager.FindByEmailAsync(loginRequest.Email);

        if (user is null || !await _userManager.CheckPasswordAsync(user, loginRequest.Password))
        {
            throw new UnauthenticatedException("Invalid email or password.");
        }

        if (user.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can login.");
        }

        var accessToken = await _jwtTokenService.GenerateAccessTokenAsync(user);

        var refreshToken = await _refreshTokenService.GenerateRefreshTokenAsync(user.Id);

        return new AuthenticationResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    public async Task<AuthenticationResponse> RefreshAccessTokenAsync(string refreshToken)
    {
        var userId = await _refreshTokenService.GetTokenUserIdAsync(refreshToken);

        if (userId is null)
        {
            throw new UnauthenticatedException("Invalid refresh token.");
        }

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());

        if (user is null)
        {
            throw new UnauthenticatedException("The user associated with this refresh token could not be found.");
        }

        if (user.AccountStatus is not AccountStatus.Active)
        {
            throw new ForbiddenException("Only active accounts can refresh their session.");
        }
        
        var newRefreshToken = await _refreshTokenService.RotateRefreshTokenAsync(refreshToken);

        if (newRefreshToken is null)
        {
            throw new UnauthenticatedException("Invalid or expired refresh token.");
        }

        var accessToken = await _jwtTokenService.GenerateAccessTokenAsync(user);

        return new AuthenticationResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken
        };
    }

    public async Task LogoutAsync(string refreshToken)
    {
        await _refreshTokenService.RevokeRefreshTokenAsync(refreshToken);
    }
}