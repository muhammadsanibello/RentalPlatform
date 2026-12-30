using Microsoft.AspNetCore.Identity;
using RentalPlatform.Application.Constants;

namespace RentalPlatform.Infrastructure.Services;

public class RoleSeeder
{
    private readonly RoleManager<IdentityRole<int>> _roleManager;

    public RoleSeeder(RoleManager<IdentityRole<int>> roleManager)
    {
        ArgumentNullException.ThrowIfNull(roleManager);

        _roleManager = roleManager;
    }

    private static readonly IReadOnlyList<string> _roles = AppRoles.All;

    public async Task InitializeAsync()
    {
        foreach (var role in _roles)
        {
            if (await _roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await _roleManager.CreateAsync(new IdentityRole<int>(role));

            if (!result.Succeeded)
            {
                var error = string.Join("; ", result.Errors.Select(e => e.Description));

                throw new InvalidOperationException(error);
            }
        }
    }
}