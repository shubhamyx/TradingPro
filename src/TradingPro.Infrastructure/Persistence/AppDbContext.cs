using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TradingPro.Application.Common.Interfaces;
using TradingPro.Domain.Entities;
using TradingPro.Infrastructure.Identity;

namespace TradingPro.Infrastructure.Persistence;

// IdentityDbContext = a normal DbContext that ALSO contains all the Identity tables.
// It implements IAppDbContext, so Application's handlers can use it through the interface.
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IAppDbContext
{
    public DbSet<Wallet> Wallets => Set<Wallet>();
    
    public DbSet<Instrument> Instruments=> Set<Instrument>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);   // MUST come first: builds the Identity tables

        // Finds every IEntityTypeConfiguration class in this project and applies it.
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}