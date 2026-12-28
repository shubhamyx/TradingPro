using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TradingPro.Application.Features.Auth.Me;

namespace TradingPro.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]   // no valid JWT → 401 before this code even runs
public class MeController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MeResponse>> Get(CancellationToken ct)
    {
        // "sub" claim = user id, written into the token by TokenService and protected by its signature.
        var userId = Guid.Parse(User.FindFirstValue("sub")!);
        return Ok(await mediator.Send(new GetMeQuery(userId), ct));
    }
}