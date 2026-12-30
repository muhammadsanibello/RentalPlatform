using RentalPlatform.Domain.Enums;
using RentalPlatform.Domain.Exceptions;

namespace RentalPlatform.Domain.Entities;
public class Tenancy
{
    public int RentalRequestId { get; private set; }
    public RentalRequest? RentalRequest { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal RentalAmount { get; private set; }
    public RentDuration Duration { get; private set; }
    public TenancyStatus Status { get; private set; } = TenancyStatus.Upcoming;
    public DateTime? TerminatedAt { get; private set; }

    public void Activate(DateOnly activationDate)
    {
        if (activationDate == default)
        {
            throw new DomainValidationException("Activation date must be specified.");
        }

        if (Status is not TenancyStatus.Upcoming)
        {
            throw new DomainConflictException("Only Upcoming tenancies can be activated.");
        }

        if (activationDate < StartDate)
        {
            throw new DomainConflictException("A tenancy cannot be activated before its start date.");
        }

        Status = TenancyStatus.Active;
    }

    public void Complete(DateOnly completionDate)
    {
        if (completionDate == default)
        {
            throw new DomainValidationException("Completion date must be specified.");
        }

        if (Status is not TenancyStatus.Active)
        {
            throw new DomainConflictException("Only active tenancies can be completed.");
        }

        if (completionDate < EndDate)
        {
            throw new DomainConflictException("A tenancy cannot be completed before its expiration date.");
        }

        Status = TenancyStatus.Completed;
    }

    public void Terminate(DateTime terminatedAt)
    {
        if (terminatedAt == default)
        {
            throw new DomainValidationException("Termination time must be specified.");
        }

        if ((Status is not TenancyStatus.Upcoming) && (Status is not TenancyStatus.Active))
        {
            throw new DomainConflictException("Only upcoming or active tenancies can be terminated.");
        }

        Status = TenancyStatus.Terminated;
        TerminatedAt = terminatedAt;
    }

    // Used by EF Core when materializing existing records.
    private Tenancy() { }

    private Tenancy(int rentalRequestId, DateOnly startDate, decimal rentalAmount, RentDuration duration)
    {
        if (rentalRequestId <= 0)
        {
            throw new DomainValidationException("Rental request Id must be greater than zero.");
        }

        if (startDate == default)
        {
            throw new DomainValidationException("Tenancy start date must be specified.");
        }

        if (rentalAmount <= 0)
        {
            throw new DomainValidationException("Rental Amount must be greater than zero.");
        }

        if (!Enum.IsDefined(duration))
        {
            throw new DomainValidationException("Invalid rent duration.");
        }

        RentalRequestId = rentalRequestId;
        StartDate = startDate;
        RentalAmount = rentalAmount;
        Duration = duration;
        EndDate = Duration is RentDuration.SixMonths ? StartDate.AddMonths(6) : StartDate.AddYears(1);
    }

    public static Tenancy Create(int rentalRequestId, DateOnly startDate, decimal rentalAmount, RentDuration duration)
    {
        return new Tenancy(rentalRequestId, startDate, rentalAmount, duration);
    }
}