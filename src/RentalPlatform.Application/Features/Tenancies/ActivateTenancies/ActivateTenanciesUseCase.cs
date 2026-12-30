using RentalPlatform.Application.Abstractions;

namespace RentalPlatform.Application.Features.Tenancies.ActivateTenancies;

public class ActivateTenanciesUseCase
{
    private readonly ISystemExecutionContext _systemContext;
    private readonly ITenancyRepository _tenancyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateTenanciesUseCase(ISystemExecutionContext systemContext, ITenancyRepository tenancyRepository, IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(systemContext);
        ArgumentNullException.ThrowIfNull(tenancyRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _systemContext = systemContext;
        _tenancyRepository = tenancyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ActivateTenanciesAsync()
    {
        var tenancies = await _tenancyRepository.GetUpcomingTenanciesReadyForActivationAsync();

        foreach (var tenancy in tenancies)
        {
            tenancy.Activate(DateOnly.FromDateTime(DateTime.UtcNow));
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
