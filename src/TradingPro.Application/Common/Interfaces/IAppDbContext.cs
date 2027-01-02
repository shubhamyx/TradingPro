using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TradingPro.Domain.Entities;

namespace TradingPro.Application.Common.Interfaces;


public interface IAppDbContext
{
    DbSet<Wallet> Wallets { get; }

    DbSet<Instrument> Instruments { get; }

    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}