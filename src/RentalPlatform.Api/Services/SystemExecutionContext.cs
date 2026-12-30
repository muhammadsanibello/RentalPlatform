using RentalPlatform.Application.Abstractions;

namespace RentalPlatform.Api.Services;

public class SystemExecutionContext : ISystemExecutionContext
{
    public bool IsSystem => true;
}
