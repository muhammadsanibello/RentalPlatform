using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Exceptions;
using RentalPlatform.Domain.Enums;

namespace RentalPlatform.Application.Features.ApplicationUser.Registration;

public class RegistrationUseCase
{
    private readonly IUserAccountService _accountService;
    private readonly IExistingUser _existingUser;

    public RegistrationUseCase(IUserAccountService accountService, IExistingUser existingUser)
    {
        ArgumentNullException.ThrowIfNull(accountService);

        ArgumentNullException.ThrowIfNull(existingUser);

        _accountService = accountService;
        _existingUser = existingUser;
    }

    private async Task CheckEmailUniquenessAsync(string email)
    {
        var existingUser = await _existingUser.CheckExistingUserAsync(email);

        if (existingUser)
        {
            throw new ConflictException("An account with this email already exists.");
        }
    }

    public async Task<RegisteredUser> RegisterUserAsync(RegisterRequest registerRequest)
    {
        ArgumentNullException.ThrowIfNull(registerRequest);

        await CheckEmailUniquenessAsync(registerRequest.Email);

        if (registerRequest.AccountType == AccountType.Landlord && string.IsNullOrWhiteSpace(registerRequest.PhoneNumber))
        {
            throw new ValidationException("Phone number is required for landlord registration.");
        }

        var registeredUser = await _accountService.RegisterUserAsync(registerRequest);

        return registeredUser;
    }
}