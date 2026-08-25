using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Application;
using TicketSalesSystem.Domain;
using TicketSalesSystem.Infrastructure;

namespace TicketSalesSystem.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EventListItem>>> List(CancellationToken ct)
    {
        var items = await db.Events.AsNoTracking()
            .Where(e => e.IsPublished && e.EventDateUtc > DateTime.UtcNow)
            .OrderBy(e => e.EventDateUtc)
            .Select(e => new EventListItem(e.Id, e.Name, e.Description, e.EventDateUtc, e.Venue!.Name))
            .ToListAsync(ct);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventDetails>> Get(Guid id, CancellationToken ct)
    {
        var ev = await db.Events.AsNoTracking()
            .Include(e => e.Venue)
            .Include(e => e.EventSections).ThenInclude(es => es.Section)
            .SingleOrDefaultAsync(e => e.Id == id && e.IsPublished, ct);
        if (ev is null) return NotFound();

        var sections = new List<EventSectionDto>();
        foreach (var es in ev.EventSections)
        {
            var available = es.Section!.Type == SectionType.Standing
                ? await db.StandingInventories.Where(x => x.EventSectionId == es.Id)
                    .Select(x => es.SaleCapacity - x.SoldQuantity - x.HeldQuantity).FirstAsync(ct)
                : await db.EventSeats.CountAsync(x => x.EventId == id && x.Seat!.SectionId == es.SectionId && x.Status == InventoryStatus.Available, ct);

            sections.Add(new EventSectionDto(es.Id, es.Section.Name, es.Section.Type, es.Price, es.SaleCapacity, available));
        }

        return Ok(new EventDetails(ev.Id, ev.Name, ev.Description, ev.EventDateUtc, ev.Venue!.Name, sections));
    }

    [HttpGet("{id:guid}/seats")]
    public async Task<ActionResult<List<SeatDto>>> Seats(Guid id, CancellationToken ct)
    {
        var seats = await db.EventSeats.AsNoTracking()
            .Include(x => x.Seat)
            .Where(x => x.EventId == id)
            .OrderBy(x => x.Seat!.RowName).ThenBy(x => x.Seat!.SeatNumber)
            .Select(x => new SeatDto(x.Id, x.Seat!.SectionId, x.Seat.RowName, x.Seat.SeatNumber, x.Status == InventoryStatus.Held && x.HeldUntilUtc <= DateTime.UtcNow ? InventoryStatus.Available : x.Status))
            .ToListAsync(ct);
        return Ok(seats);
    }
}
