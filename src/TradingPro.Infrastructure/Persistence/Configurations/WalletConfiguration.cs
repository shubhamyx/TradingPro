using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingPro.Domain.Entities;
using TradingPro.Infrastructure.Identity;

namespace TradingPro.Infrastructure.Persistence.Configurations;

// "Fluent configuration": describes the table in Infrastructure, so the
// Domain class stays clean (no [Key], [MaxLength] attributes on Wallet).
public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> b)
    {
        b.ToTable("Wallets");
        b.HasKey(w => w.Id);

        // decimal(18,2): up to 16 digits before the point, 2 after (paise).
        b.Property(w => w.Balance).HasPrecision(18, 2);
        b.Property(w => w.Currency).HasMaxLength(3).IsRequired();

        // Unique index: the DATABASE itself refuses a second wallet for a user.
        b.HasIndex(w => w.UserId).IsUnique();

        // Foreign key to the Users table; deleting a user deletes their wallet.
        b.HasOne<ApplicationUser>()
         .WithOne()
         .HasForeignKey<Wallet>(w => w.UserId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}