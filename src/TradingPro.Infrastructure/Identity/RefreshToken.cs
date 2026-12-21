namespace TradingPro.Infrastructure.Identity;

// One row per refresh token ever issued.
// It's an auth detail, not a business concept, so it lives in Infrastructure, not Domain.
public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    // We store a SHA-256 HASH, never the token itself. If the database ever
    // leaked, the hashes are useless for logging in (same idea as password hashes).
    public string TokenHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }   // set on logout or when rotated

    // Computed in C#, not stored: usable = not revoked and not expired.
    public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;
}