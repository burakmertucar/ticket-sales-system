using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSalesSystem.Application;

namespace TicketSalesSystem.API.Controllers;

[ApiController]
[Authorize]
[Route("api/reservations")]
public class ReservationsController(IReservationService reservations) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReservationResponse>> Create(ReservationRequest request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();
        return Ok(await reservations.CreateAsync(userId, request, ct));
    }
}
