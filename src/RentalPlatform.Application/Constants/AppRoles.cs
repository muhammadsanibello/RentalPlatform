namespace RentalPlatform.Application.Constants;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Landlord = "Landlord";
    public const string Tenant = "Tenant";

    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly([Admin, Landlord, Tenant]);
}