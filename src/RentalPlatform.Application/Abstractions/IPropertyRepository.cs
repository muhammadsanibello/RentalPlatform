using RentalPlatform.Domain.Entities;

namespace RentalPlatform.Application.Abstractions;

public interface IPropertyRepository
{
    Task CreateAsync(Property property);
    Task<Property?> GetUserPropertyAsync(int userId, int propertyId);
    Task<Property?> GetPropertyAsync(int propertyId);
    Task<IReadOnlyCollection<Property>> GetUserPropertiesAsync(int userId);
}