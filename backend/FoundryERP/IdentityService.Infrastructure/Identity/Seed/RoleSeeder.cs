using Microsoft.AspNetCore.Identity;

namespace IdentityService.Infrastructure.Identity.Seed;

public static class RoleSeeder
{
    private static readonly string[] Roles =
    {
        "SuperAdmin",
        "CompanyAdmin",
        "ProductionManager",
        "InventoryManager",
        "PurchaseManager",
        "SalesManager",
        "QualityManager",
        "MaintenanceManager",
        "Supervisor",
        "Employee"
    };

    public static async Task SeedAsync(
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var role in Roles)
        {
            var roleExists = await roleManager.RoleExistsAsync(role);

            if (!roleExists)
            {
                var identityRole = new IdentityRole<Guid>
                {
                    Id = Guid.NewGuid(),
                    Name = role
                };

                var result = await roleManager.CreateAsync(identityRole);

                if (!result.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        result.Errors.Select(x => x.Description));

                    throw new InvalidOperationException(
                        $"Failed to create role {role}: {errors}");
                }
            }
        }
    }
}