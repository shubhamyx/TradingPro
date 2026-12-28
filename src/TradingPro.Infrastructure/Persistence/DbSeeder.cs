using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradingPro.Domain.Entities;
using TradingPro.Infrastructure.Identity;

namespace TradingPro.Infrastructure.Persistence;

// Runs at startup. Safe to run every time: it only creates what's missing ("idempotent").
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        // Scoped services (DbContext, UserManager) need a scope outside of an HTTP request.
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in new[] { Roles.Trader, Roles.Admin })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        if (await userManager.FindByEmailAsync(email) is not null) return;   // already seeded

        var admin = new ApplicationUser { Id = Guid.NewGuid(), UserName = email, Email = email, FullName = "Administrator" };
        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(admin, Roles.Admin);

        // Every user has a wallet (so /api/me works for admin too); admin starts at 0.
        var db = sp.GetRequiredService<AppDbContext>();
        db.Wallets.Add(Wallet.Create(admin.Id, 0m));
        await db.SaveChangesAsync();
    }
}