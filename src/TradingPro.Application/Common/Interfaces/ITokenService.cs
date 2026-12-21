using TradingPro.Application.Common.Models;

namespace TradingPro.Application.Common.Interfaces;

public interface ITokenService
{
    // Creates a JWT access token + a new refresh token (stored hashed in DB).
    Task<AuthTokens> CreateTokensAsync(UserInfo user, CancellationToken ct);

    // Swaps a valid refresh token for a fresh pair (old one gets revoked = rotation).
    // Returns null if the token is unknown, expired or already used.
    Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct);

    Task RevokeAsync(string refreshToken, CancellationToken ct);
}