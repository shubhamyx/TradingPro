using MediatR;
using TradingPro.Application.Common.Interfaces;
using TradingPro.Application.Common.Models;

namespace TradingPro.Application.Features.Auth.Refresh;

// The refresh token comes from the HttpOnly cookie (the controller reads it).
public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthTokens>;

public class RefreshTokenCommandHandler(ITokenService tokens)
    : IRequestHandler<RefreshTokenCommand, AuthTokens>
{
    public async Task<AuthTokens> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        return await tokens.RefreshAsync(request.RefreshToken, ct)
               ?? throw new UnauthorizedAccessException("Session expired. Please log in again.");
    }
}