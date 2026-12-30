using RentalPlatform.Domain.Enums;
using RentalPlatform.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public string FirstName { get; private set; }
    public string? MiddleName { get; private set; }
    public string LastName { get; private set; }
    public AccountType AccountType { get; private set; }
    public AccountStatus AccountStatus { get; private set; } = AccountStatus.Active;
    public DateTime CreatedAt { get; private set; }

    public ICollection<Property> Properties { get; private set; } = new List<Property>();

    public ICollection<ListingReview> Reviews { get; private set; } = new List<ListingReview>();

    public ICollection<RentalRequest> RentalRequests { get; private set; } = new List<RentalRequest>();

    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    public void Suspend()
    {
        if (AccountStatus is not AccountStatus.Active)
        {
            throw new DomainConflictException("Only active accounts can be suspended.");
        }

        AccountStatus = AccountStatus.Suspended;
    }

    public void Deactivate()
    {
        if (AccountStatus is AccountStatus.Deactivated)
        {
            throw new DomainConflictException("Only active or suspended accounts can be deactivated.");
        }

        AccountStatus = AccountStatus.Deactivated;
    }

    public void Unsuspend()
    {
        if (AccountStatus is not AccountStatus.Suspended)
        {
            throw new DomainConflictException("Only suspended accounts can be unsuspended.");
        }

        AccountStatus = AccountStatus.Active;
    }

    // Used by EF Core when materializing existing records.
    private ApplicationUser() { }

    private ApplicationUser(string firstName, string? middleName, string lastName, AccountType accountType, string email, string? phoneNumber, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new DomainValidationException("First name is required.");
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new DomainValidationException("Last name is required.");
        }

        if (!Enum.IsDefined(accountType))
        {
            throw new DomainValidationException("Invalid account type.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainValidationException("Email address is required.");
        }

        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new DomainValidationException("A valid email address is required.");
        }

        if (createdAt == default)
        {
            throw new DomainValidationException("Account creation time must be specified.");
        }

        FirstName = firstName;
        MiddleName = string.IsNullOrWhiteSpace(middleName) ? null : middleName;
        LastName = lastName;
        AccountType = accountType;
        UserName = email.Trim();
        Email = email.Trim();
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber;
        CreatedAt = createdAt;
    }

    // Provide a controlled entry point for creating an application user account.
    public static ApplicationUser Create(string firstName, string? middleName, string lastName, AccountType accountType, string email, string? phoneNumber, DateTime createdAt)
    {
        return new ApplicationUser(firstName, middleName, lastName, accountType, email, phoneNumber, createdAt);
    }
}