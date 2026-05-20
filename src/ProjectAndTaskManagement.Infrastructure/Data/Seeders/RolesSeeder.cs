using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectAndTaskManagement.Domain.Enums;

namespace ProjectAndTaskManagement.Infrastructure.Data.Seeders;

public static class RolesSeeder
{
    public static async Task SeedRolesAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        
        // is there are any role in database skip seeding
        var isExistingRoles = await roleManager.Roles.AnyAsync();
        if (isExistingRoles)
        {
            return;
        }

        foreach (var role in Enum.GetNames<AppRoles>())
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }
}
