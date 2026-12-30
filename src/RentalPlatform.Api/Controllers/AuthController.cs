using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Features.ApplicationUser.Login;
using RentalPlatform.Application.Features.ApplicationUser.Registration;
using RentalPlatform.Application.Exceptions;
using Microsoft.AspNetCore.Antiforgery;

namespace RentalPlatform.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly RegistrationUseCase _registrationUseCase;
    private readonly LoginUseCase _loginUseCase;
    private readonly ICurrentUser _currentUser;
    private readonly IUserAccountReader _userAccountReader;

    public AuthController(RegistrationUseCase registrationUseCase, LoginUseCase loginUseCase, ICurrentUser currentUser, IUserAccountReader userAccountReader)
    {
        ArgumentNullException.ThrowIfNull(registrationUseCase);
        ArgumentNullException.ThrowIfNull(loginUseCase);
        ArgumentNullException.ThrowIfNull(currentUser);
        ArgumentNullException.ThrowIfNull(userAccountReader);

        _registrationUseCase = registrationUseCase;
        _loginUseCase = loginUseCase;
        _currentUser = currentUser;
        _userAccountReader = userAccountReader;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest registerRequest)
    {
        var registeredUser = await _registrationUseCase.RegisterUserAsync(registerRequest);

        return StatusCode(StatusCodes.Status201Created, registeredUser);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        var authenticationResponse = await _loginUseCase.LoginUserAsync(loginRequest);

        Response.Cookies.Append("refreshToken", authenticationResponse.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            Path = "/api/auth"
        });

        return Ok(new
        {
            AccessToken = authenticationResponse.AccessToken,
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser()
    {
        var currentUser = await _userAccountReader.GetCurrentUserInfoAsync(_currentUser.UserId!.Value);

        if (currentUser is null)
        {
            throw new UnauthenticatedException("The current user's account could not be found.");
        }

        return Ok(new CurrentUserResponse
        {
            Id = currentUser.Id,
            FirstName = currentUser.FirstName,
            LastName = currentUser.LastName,
            Email = currentUser.Email,
            AccountType = currentUser.AccountType,
            AccountStatus = currentUser.AccountStatus,
            Roles = currentUser.Roles,
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromServices] IAntiforgery antiforgery)
    {
        await antiforgery.ValidateRequestAsync(HttpContext);

        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new UnauthenticatedException("Refresh token is missing.");
        }

        var authenticationResponse = await _loginUseCase.RefreshAccessTokenAsync(refreshToken);

        Response.Cookies.Append("refreshToken", authenticationResponse.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            Path = "/api/auth"
        });

        return Ok(new
        {
            AccessToken = authenticationResponse.AccessToken
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromServices] IAntiforgery antiforgery)
    {
        await antiforgery.ValidateRequestAsync(HttpContext);

        var refreshToken = Request.Cookies["refreshToken"];

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await _loginUseCase.LogoutAsync(refreshToken);
        }

        Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/api/auth"
        });

        return NoContent();
    }

    [HttpGet("csrf-token")]
    public IActionResult GetCsrfToken([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            csrfToken = tokens.RequestToken
        });
    }
}