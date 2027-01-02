using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradingPro.Domain.Entities;

namespace TradingPro.Infrastructure.Persistence.Configurations;

public class InstrumentConfiguration : IEntityTypeConfiguration<Instrument>
{
    public void Configure(EntityTypeBuilder<Instrument> b)
    {
        b.ToTable("Instruments");
        b.HasKey(i => i.Id);
        b.Property(i => i.Symbol).HasMaxLength(20).IsRequired();
        b.HasIndex(i => i.Symbol).IsUnique();          // no two RELIANCE rows
        b.Property(i => i.Name).HasMaxLength(100).IsRequired();
        b.Property(i => i.Exchange).HasMaxLength(10).IsRequired();
        b.Property(i => i.TickSize).HasPrecision(18, 4);
        b.Property(i => i.ReferencePrice).HasPrecision(18, 2);
    }
}
