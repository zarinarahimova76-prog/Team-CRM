using CRM.Application.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CRM.Infrastructure.Identity;

public sealed class IdentityBootstrapService(
    IServiceScopeFactory scopeFactory,
    IOptions<BootstrapAdminOptions> bootstrapOptions,
    ILogger<IdentityBootstrapService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        foreach (var role in new[] { RoleNames.Admin, RoleNames.Teacher, RoleNames.Student })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role '{role}': {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
                }
            }
        }

        var options = bootstrapOptions.Value;
        if (!options.Enabled)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(options.Email) || string.IsNullOrWhiteSpace(options.Password))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin is enabled but BootstrapAdmin:Email or BootstrapAdmin:Password is missing.");
        }

        var admins = await userManager.GetUsersInRoleAsync(RoleNames.Admin);
        if (admins.Count > 0)
        {
            logger.LogInformation("An Admin account already exists; bootstrap account creation was skipped.");
            return;
        }

        var existingUser = await userManager.FindByEmailAsync(options.Email.Trim());
        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "The configured bootstrap email belongs to a non-admin account. Refusing to promote it automatically.");
        }

        var admin = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = options.Email.Trim(),
            Email = options.Email.Trim(),
            EmailConfirmed = true
        };
        var createResult = await userManager.CreateAsync(admin, options.Password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not create bootstrap Admin: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
        }

        var addRoleResult = await userManager.AddToRoleAsync(admin, RoleNames.Admin);
        if (!addRoleResult.Succeeded)
        {
            await userManager.DeleteAsync(admin);
            throw new InvalidOperationException(
                $"Could not assign bootstrap Admin role: {string.Join("; ", addRoleResult.Errors.Select(error => error.Description))}");
        }

        logger.LogWarning("Created the initial Admin account from bootstrap configuration. Disable bootstrap after first setup.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
