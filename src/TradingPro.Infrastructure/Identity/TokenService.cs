using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TradingPro.Application.Common.Interfaces;
using TradingPro.Application.Common.Models;
using TradingPro.Infrastructure.Persistence;

namespace TradingPro.Infrastructure.Identity;

public class TokenService(AppDbContext db, IOptions<JwtSettings> options, IIdentityService identity) : ITokenService
{
    private readonly JwtSettings _settings = options.Value;

    public async Task<AuthTokens> CreateTokensAsync(UserInfo user, CancellationToken ct)
    {
        var now = DateTime.UtcNow;   // always UTC on the server: no timezone bugs
        var accessExpires = now.AddMinutes(_settings.AccessTokenMinutes);
        var refreshExpires = now.AddDays(_settings.RefreshTokenDays);

        var accessToken = CreateAccessToken(user, now, accessExpires);
        var refreshToken = GenerateRefreshToken();

        db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = Hash(refreshToken),   // store the hash only
            CreatedAt = now,
            ExpiresAt = refreshExpires
        });
        await db.SaveChangesAsync(ct);

        // The raw refresh token goes back to the controller (→ HttpOnly cookie), never stored.
        return new AuthTokens(accessToken, accessExpires, refreshToken, refreshExpires);
    }

    public async Task<AuthTokens?> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (stored is null || !stored.IsActive) return null;

        // ROTATION: this token is now used up. A stolen copy becomes worthless.
        stored.RevokedAt = DateTime.UtcNow;

        var user = await identity.GetUserAsync(stored.UserId, ct);
        if (user is null)
        {
            await db.SaveChangesAsync(ct);
            return null;
        }

        // Saves the revocation AND the new token in one SaveChanges.
        return await CreateTokensAsync(user, ct);
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken ct)
    {
        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (stored is { RevokedAt: null })   // "stored is not null AND not yet revoked"
        {
            stored.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }

    private string CreateAccessToken(UserInfo user, DateTime now, DateTime expires)
    {
        // Claims = facts written inside the token. The API reads them on each request
        // without touching the database (that's why JWT is fast).
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),   // "subject" = user id
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // unique token id
        };
        claims.AddRange(user.Roles.Select(r => new Claim("role", r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SigningKey));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            // HMAC-SHA256 signature: anyone can READ a JWT, but nobody can CHANGE it
            // (e.g. add "Admin") without the signing key, or the signature breaks.
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    // 64 cryptographically random bytes: impossible to guess.
    private static string GenerateRefreshToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}