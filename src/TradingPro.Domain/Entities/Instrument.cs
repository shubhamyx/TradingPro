using TradingPro.Domain.Exceptions;

namespace TradingPro.Domain.Entities;

// A tradable stock, e.g. RELIANCE on NSE.
public class Instrument
{
    public Guid Id { get; private set; }
    public string Symbol { get; private set; } = string.Empty;    // "RELIANCE"
    public string Name { get; private set; } = string.Empty;      // "Reliance Industries"
    public string Exchange { get; private set; } = string.Empty;  // "NSE"

    // Smallest allowed price step. On NSE most stocks move in ₹0.05 steps,
    // so ₹1450.03 is not a valid price, but ₹1450.05 is.
    public decimal TickSize { get; private set; }

    // Starting price for the simulator (like "yesterday's close").
    public decimal ReferencePrice { get; private set; }

    public bool IsActive { get; private set; }

    private Instrument() { }

    public static Instrument Create(string symbol, string name, string exchange, decimal tickSize, decimal referencePrice)
    {
        if (string.IsNullOrWhiteSpace(symbol) || symbol.Length > 20)
            throw new DomainException("Symbol is required and must be at most 20 characters.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name is required.");
        if (tickSize <= 0)
            throw new DomainException("Tick size must be positive.");
        if (referencePrice <= 0 || referencePrice % tickSize != 0)
            throw new DomainException("Reference price must be positive and a multiple of the tick size.");

        return new Instrument
        {
            Id = Guid.NewGuid(),
            Symbol = symbol.Trim().ToUpperInvariant(),   // always stored as "RELIANCE", never "reliance"
            Name = name.Trim(),
            Exchange = exchange.Trim().ToUpperInvariant(),
            TickSize = tickSize,
            ReferencePrice = referencePrice,
            IsActive = true
        };
    }

    // Snaps any price to the nearest valid tick, and never below one tick.
    // 1450.03 → 1450.05, 1450.02 → 1450.00. The simulator (and later orders) use this.
    public decimal RoundToTick(decimal price)
    {
        var ticks = Math.Round(price / TickSize, MidpointRounding.AwayFromZero);
        return Math.Max(ticks, 1) * TickSize;
    }
}