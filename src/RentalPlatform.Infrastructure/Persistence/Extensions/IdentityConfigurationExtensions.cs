using Microsoft.EntityFrameworkCore;

namespace RentalPlatform.Infrastructure.Persistence.Extensions;

public static class IdentityConfigurationExtensions
{
    public static void ConfigureIdentityTables(this ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();

            if (tableName != null && tableName.StartsWith("AspNet"))
            {
                entityType.SetTableName(tableName["AspNet".Length..]);
            }
        }
    }
}
