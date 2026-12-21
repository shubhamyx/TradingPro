namespace TradingPro.Infrastructure.Identity;

// Constants instead of typing "Trader" everywhere: a typo becomes a compile error.
public static class Roles
{
    public const string Trader = "Trader";
    public const string Admin = "Admin";
}