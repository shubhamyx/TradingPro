using MediatR;
using Microsoft.EntityFrameworkCore;
using TradingPro.Application.Common.Interfaces;

namespace TradingPro.Application.Features.Auth.Me;

// A QUERY: reads data, changes nothing. (Command = change, Query = read: that's the "CQRS" split.)
public record GetMeQuery(Guid UserId) : IRequest<MeResponse>;

public record MeResponse(
    Guid Id, string Email, string FullName, IReadOnlyList<string> Roles,
    decimal Balance, string Currency);

public class GetMeQueryHandler(IAppDbContext db, IIdentityService identity)
    : IRequestHandler<GetMeQuery, MeResponse>
{
    public async Task<MeResponse> Handle(GetMeQuery query, CancellationToken ct)
    {
        var user = await identity.GetUserAsync(query.UserId, ct)
                   ?? throw new UnauthorizedAccessException("User not found.");

        // AsNoTracking: read-only, so EF skips change tracking (faster).
        var wallet = await db.Wallets.AsNoTracking()
                         .FirstOrDefaultAsync(w => w.UserId == query.UserId, ct)
                     ?? throw new InvalidOperationException("Wallet missing for user.");

        return new MeResponse(user.Id, user.Email, user.FullName, user.Roles,
                              wallet.Balance, wallet.Currency);
    }   
}