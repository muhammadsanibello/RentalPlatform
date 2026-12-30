using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Abstractions;

public interface ITenancyRepository
{
    Task CreateAsync(Tenancy tenancy);
    Task<Tenancy?> GetTenancyAsync(int tenancyId);
    Task<IReadOnlyCollection<Tenancy>> GetUpcomingTenanciesReadyForActivationAsync();
    Task<IReadOnlyCollection<Tenancy>> GetActiveTenanciesReadyForCompletionAsync();
}