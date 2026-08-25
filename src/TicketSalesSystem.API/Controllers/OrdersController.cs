using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Application;
using TicketSalesSystem.Domain;
using TicketSalesSystem.Infrastructure;

namespace TicketSalesSystem.API.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController(ApplicationDbContext db, IPaymentService payment) : ControllerBase
{
    [HttpPost("checkout")]
    public async Task<ActionResult<OrderResponse>> Checkout(CheckoutRequest request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return Unauthorized();

        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        var reservation = await db.Reservations.Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Id == request.ReservationId && x.UserId == userId, ct);

        if (reservation is null) return NotFound("Rezervasyon bulunamadı.");
        if (reservation.Status != ReservationStatus.Active || reservation.ExpiresAtUtc <= DateTime.UtcNow)
            return BadRequest("Rezervasyonun süresi dolmuş.");

        if (!await payment.PayAsync(reservation.TotalAmount, request.PaymentSucceeds, ct))
        {
            await tx.RollbackAsync(ct);
            return BadRequest("Ödeme başarısız.");
        }

        var order = new Order
        {
            UserId = userId,
            ReservationId = reservation.Id,
            TotalAmount = reservation.TotalAmount,
            Status = OrderStatus.Paid
        };

        foreach (var item in reservation.Items)
        {
            if (item.EventSeatId.HasValue)
            {
                var seat = await db.EventSeats.SingleAsync(x => x.Id == item.EventSeatId.Value, ct);
                if (seat.Status != InventoryStatus.Held || seat.ReservationId != reservation.Id || seat.HeldUntilUtc <= DateTime.UtcNow)
                    return BadRequest("Seçilen koltuk artık uygun değil.");

                seat.Status = InventoryStatus.Sold;
                seat.ReservationId = null;
                seat.HeldUntilUtc = null;

                order.Tickets.Add(new Ticket
                {
                    EventId = reservation.EventId,
                    EventSectionId = item.EventSectionId,
                    SeatId = seat.SeatId,
                    FinalPrice = item.UnitPrice
                });
            }
            else
            {
                var inv = await db.StandingInventories.SingleAsync(x => x.EventSectionId == item.EventSectionId, ct);
                if (inv.HeldQuantity < item.Quantity) return BadRequest("Ayakta alan rezervasyonu geçersiz.");
                inv.HeldQuantity -= item.Quantity;
                inv.SoldQuantity += item.Quantity;

                for (var i = 0; i < item.Quantity; i++)
                    order.Tickets.Add(new Ticket
                    {
                        EventId = reservation.EventId,
                        EventSectionId = item.EventSectionId,
                        FinalPrice = item.UnitPrice
                    });
            }
        }

        reservation.Status = ReservationStatus.Completed;
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return Ok(new OrderResponse(order.Id, order.TotalAmount,
            order.Tickets.Select(x => new TicketDto(x.TicketNumber, x.EventId, x.SeatId, x.FinalPrice)).ToList()));
    }

    [HttpGet("my-tickets")]
    public async Task<ActionResult<List<TicketDto>>> MyTickets(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var tickets = await db.Tickets.AsNoTracking()
            .Where(t => t.Order!.UserId == userId && t.Order.Status == OrderStatus.Paid)
            .Select(t => new TicketDto(t.TicketNumber, t.EventId, t.SeatId, t.FinalPrice))
            .ToListAsync(ct);
        return Ok(tickets);
    }
}
