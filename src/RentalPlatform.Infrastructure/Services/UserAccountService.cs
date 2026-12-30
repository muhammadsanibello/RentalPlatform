using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Abstractions;
using RentalPlatform.Application.DTOs;
using RentalPlatform.Application.Constants;
using RentalPlatform.Infrastructure.Identity;
using RentalPlatform.Domain.Enums;
using RentalPlatform.Infrastructure.Persistence;
using RentalPlatform.Application.Exceptions;

namespace RentalPlatform.Infrastructure.Services;

public class UserAccountService : IUserAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RentalPlatformDbContext _dbContext;

    public UserAccountService(UserManager<ApplicationUser> userManager, RentalPlatformDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(userManager);

        ArgumentNullException.ThrowIfNull(dbContext);

        _userManager = userManager;
        _dbContext = dbContext;
    }

    public async Task<RegisteredUser> RegisterUserAsync(RegisterRequest registerUser)
    {
        ArgumentNullException.ThrowIfNull(registerUser);

        var user = ApplicationUser.Create(
            registerUser.FirstName, 
            registerUser.MiddleName, 
            registerUser.LastName,
            registerUser.AccountType,
            registerUser.Email,
            registerUser.PhoneNumber,
            DateTime.UtcNow);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var registrationResult = await _userManager.CreateAsync(user, registerUser.Password);

        if (!registrationResult.Succeeded)
        {
            HandleIdentityErrors(registrationResult);
        }

        var role = user.AccountType switch
        {
            AccountType.Landlord => AppRoles.Landlord,
            AccountType.Tenant => AppRoles.Tenant,
            _ => throw new InvalidOperationException("Unsupported account type.")
        };

        var roleAssignResult = await _userManager.AddToRoleAsync(user, role);

        if (!roleAssignResult.Succeeded)
        {
            var error = string.Join("; ", roleAssignResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(error);
        }

        await transaction.CommitAsync();

        return new RegisteredUser
        {
            Id = user.Id,
            FirstName = user.FirstName,
            MiddleName = user.MiddleName,
            LastName = user.LastName,
            AccountType = user.AccountType,
            Email = registerUser.Email,
            PhoneNumber = user.PhoneNumber
        };
    }

    private static void HandleIdentityErrors(IdentityResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        var errors = result.Errors.ToList();

        var message = string.Join("; ", errors.Select(e => e.Description));

        if (errors.Any(e => e.Code.StartsWith("Duplicate")))
        {
            throw new ConflictException(message);
        }

        if (errors.Any(e => e.Code.StartsWith("Password") || e.Code.StartsWith("Invalid")))
        {
            throw new ValidationException(message);
        }

        throw new InvalidOperationException(message);
    }
}