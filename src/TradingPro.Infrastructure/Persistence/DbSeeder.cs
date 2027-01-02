using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

        // 1) Stocks first: the early "return"s below must not skip this.
        await SeedInstrumentsAsync(sp.GetRequiredService<AppDbContext>());

        // 2) Roles
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in new[] { Roles.Trader, Roles.Admin })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        // 3) Admin user (only if configured in user-secrets)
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

    // Starting prices are rough, rounded values for the SIMULATOR only, not real quotes.
    private static async Task SeedInstrumentsAsync(AppDbContext db)
    {
        if (await db.Instruments.AnyAsync()) return;   // already seeded

        db.Instruments.AddRange(
            Instrument.Create("RELIANCE", "Reliance Industries", "NSE", 0.05m, 1450.00m),
            Instrument.Create("TCS", "Tata Consultancy Services", "NSE", 0.05m, 3300.00m),
            Instrument.Create("INFY", "Infosys", "NSE", 0.05m, 1550.00m),
            Instrument.Create("HDFCBANK", "HDFC Bank", "NSE", 0.05m, 1700.00m),
            Instrument.Create("ICICIBANK", "ICICI Bank", "NSE", 0.05m, 1400.00m),
            Instrument.Create("SBIN", "State Bank of India", "NSE", 0.05m, 800.00m),
            Instrument.Create("BHARTIARTL", "Bharti Airtel", "NSE", 0.05m, 1900.00m),
            Instrument.Create("ITC", "ITC", "NSE", 0.05m, 420.00m),
            Instrument.Create("LT", "Larsen & Toubro", "NSE", 0.05m, 3600.00m),
            Instrument.Create("HINDUNILVR", "Hindustan Unilever", "NSE", 0.05m, 2400.00m));

        await db.SaveChangesAsync();
    }
}