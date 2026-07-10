using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Domain.Identity;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    private static readonly string[] Roles = ["User", "Admin"];
    private const string AdminEmail = "admin@myapp.local";
    private const string AdminPassword = "Admin123!";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = services.CreateScope();
        IServiceProvider provider = scope.ServiceProvider;

        AppDbContext context = provider.GetRequiredService<AppDbContext>();
        RoleManager<ApplicationRole> roleManager = provider.GetRequiredService<RoleManager<ApplicationRole>>();
        UserManager<ApplicationUser> userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync(cancellationToken);

        foreach (string role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new ApplicationRole(role));
        }

        if (await userManager.FindByEmailAsync(AdminEmail) is not null)
            return;

        ApplicationUser admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = AdminEmail,
            Email = AdminEmail,
            FirstName = "System",
            LastName = "Admin",
            EmailConfirmed = true
        };

        await userManager.CreateAsync(admin, AdminPassword);
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}
