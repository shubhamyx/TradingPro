using System.Globalization;
using TradingPro.Domain.Entities;
using TradingPro.Domain.Exceptions;

namespace TradingPro.UnitTests.Domain;

public class InstrumentTests
{
    private static Instrument Reliance() => Instrument.Create("reliance", "Reliance Industries", "nse", 0.05m, 1450.00m);

    // Attributes can't hold decimals, and double is inexact (0.05 isn't really 0.05 in double),
    // so test data comes in as strings and is parsed straight to decimal.
    private static decimal D(string s) => decimal.Parse(s, CultureInfo.InvariantCulture);

    [Fact]
    public void Create_NormalisesSymbolAndExchange()
    {
        var i = Reliance();
        Assert.Equal("RELIANCE", i.Symbol);
        Assert.Equal("NSE", i.Exchange);
        Assert.True(i.IsActive);
    }

    [Fact]
    public void Create_PriceNotOnTick_Throws()
    {
        Assert.Throws<DomainException>(() => Instrument.Create("X", "X Ltd", "NSE", 0.05m, 100.03m));
    }

    // [Theory] + [InlineData] = ONE test method run with several inputs.
    [Theory]
    [InlineData("1450.03", "1450.05")]
    [InlineData("1450.02", "1450.00")]
    [InlineData("1450.025", "1450.05")]   // exactly halfway rounds up (AwayFromZero)
    [InlineData("0.01", "0.05")]          // never below one tick
    [InlineData("-5", "0.05")]            // never negative
    public void RoundToTick_SnapsToNearestValidTick(string input, string expected)
    {
        var result = Reliance().RoundToTick(D(input));
        Assert.Equal(D(expected), result);
    }
}