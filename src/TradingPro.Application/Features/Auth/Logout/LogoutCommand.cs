using MediatR;
using TradingPro.Application.Common.Interfaces;

namespace TradingPro.Application.Features.Auth.Logout;

// IRequest with no <T> = a command that returns nothing.
public record LogoutCommand(string RefreshToken) : IRequest;

public class LogoutCommandHandler(ITokenService tokens) : IRequestHandler<LogoutCommand>
{
    public Task Handle(LogoutCommand request, CancellationToken ct) =>
        tokens.RevokeAsync(request.RefreshToken, ct);
}