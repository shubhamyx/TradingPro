using TradingPro.Domain.Entities;
using TradingPro.Domain.Exceptions;

namespace TradingPro.UnitTests.Domains;

public class WalletTests
{
    private static Wallet NewWallet(decimal balance = 1000m) =>
        Wallet.Create(Guid.NewGuid(), balance);

    [Fact]
    public void Create_ValidUser_SetsBalanceAndCurrency()
    {
        var wallet = NewWallet(1000m);
        Assert.Equal(1000m, wallet.Balance);
        Assert.Equal("INR", wallet.Currency);
    }

    [Fact]
    public void Create_EmptyUserId_Throws()
    {
        Assert.Throws<DomainException>(() => Wallet.Create(Guid.Empty, 100m));
    }

    [Fact]
    public void Credit_IncreasesBalance()
    {
        var wallet = NewWallet(1000m);
        wallet.Credit(250m);
        Assert.Equal(1250m, wallet.Balance);
    }

    [Fact]
    public void Credit_Zero_Throws()
    {
        var wallet = NewWallet();
        Assert.Throws<DomainException>(() => wallet.Credit(0m));
    }

    [Fact]
    public void Debit_MoreThanBalance_ThrowsAndBalanceUnchanged()
    {
        var wallet = NewWallet(100m);
        Assert.Throws<DomainException>(() => wallet.Debit(500m));
        Assert.Equal(100m, wallet.Balance);   // rule broke, nothing changed
    }

    [Fact]
    public void Debit_ValidAmount_DecreasesBalance()
    {
        var wallet = NewWallet(1000m);
        wallet.Debit(400m);
        Assert.Equal(600m, wallet.Balance);
    }
}