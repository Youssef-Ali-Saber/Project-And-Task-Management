using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectAndTaskManagement.Application.Configurations;
using ProjectAndTaskManagement.Domain.Enums;

namespace ProjectAndTaskManagement.Infrastructure.Data.Seeders;

public static class AdminUserSeeder
{
    public static async Task SeedAdminUserAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser<Guid>>>();

        var adminConfigs = new AdminUserConfigurations();
        configuration.Bind(AdminUserConfigurations.SectionName, adminConfigs);

        if (string.IsNullOrWhiteSpace(adminConfigs.Email) ||
            string.IsNullOrWhiteSpace(adminConfigs.UserName) ||
            string.IsNullOrWhiteSpace(adminConfigs.Password))
        {
            return;
        }

        var adminUser = await userManager.FindByEmailAsync(adminConfigs.Email);
        
        if (adminUser != null)
        {
            return;
        }
        
        adminUser = new IdentityUser<Guid>
        {
            UserName = adminConfigs.UserName,
            Email = adminConfigs.Email,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(adminUser, adminConfigs.Password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to seed admin user: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
        }
        
        var addToRoleResult = await userManager.AddToRoleAsync(adminUser, nameof(AppRoles.Admin));
        
        if (!addToRoleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to assign admin role to user: {string.Join(", ", addToRoleResult.Errors.Select(e => e.Description))}");
        }
    }
}
