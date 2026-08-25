using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Application;
using TicketSalesSystem.Domain;
using TicketSalesSystem.Infrastructure;

namespace TicketSalesSystem.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin")]
public class AdminController(ApplicationDbContext db, UserManager<AppUser> userManager, IDiscountService discountService) : ControllerBase
{
    [HttpGet("venues")]
    public async Task<ActionResult<List<VenueAdminDto>>> Venues(CancellationToken ct)
    {
        var venues = await db.Venues.AsNoTracking().Include(v => v.Sections).ThenInclude(s => s.Seats)
            .OrderBy(v => v.Name)
            .Select(v => new VenueAdminDto(v.Id, v.Name, v.Address,
                v.Sections.OrderBy(s => s.Name).Select(s => new SectionAdminDto(s.Id, s.Name, s.Type, s.Capacity, s.Seats.Count)).ToList()))
            .ToListAsync(ct);
        return Ok(venues);
    }

    [HttpPost("venues")]
    public async Task<IActionResult> CreateVenue(CreateVenueRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Salon adı zorunludur.");
        var venue = new Venue { Name = request.Name.Trim(), Address = request.Address.Trim() };
        db.Venues.Add(venue);
        await db.SaveChangesAsync(ct);
        return Ok(venue.Id);
    }

    [HttpPost("venues/{venueId:guid}/sections")]
    public async Task<IActionResult> CreateSection(Guid venueId, CreateSectionRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Bölüm adı zorunludur.");
        if (!await db.Venues.AnyAsync(x => x.Id == venueId, ct)) return NotFound("Salon bulunamadı.");
        if (request.Capacity <= 0) return BadRequest("Kapasite 0'dan büyük olmalıdır.");
        if (!Enum.IsDefined(request.Type)) return BadRequest("Geçersiz bölüm tipi.");

        var section = new Section { VenueId = venueId, Name = request.Name.Trim(), Type = request.Type, Capacity = request.Capacity };
        db.Sections.Add(section);
        await db.SaveChangesAsync(ct);
        return Ok(section.Id);
    }

    [HttpPost("sections/{sectionId:guid}/seats")]
    public async Task<IActionResult> CreateSeat(Guid sectionId, CreateSeatRequest request, CancellationToken ct)
    {
        var section = await db.Sections.FindAsync([sectionId], ct);
        if (section is null) return NotFound("Bölüm bulunamadı.");
        if (section.Type != SectionType.Seated) return BadRequest("Sadece oturmalı bölümlere koltuk eklenebilir.");
        if (request.SeatNumber <= 0 || string.IsNullOrWhiteSpace(request.RowName)) return BadRequest("Geçersiz koltuk.");
        var row = request.RowName.Trim().ToUpperInvariant();
        if (await db.Seats.AnyAsync(x => x.SectionId == sectionId && x.RowName == row && x.SeatNumber == request.SeatNumber, ct))
            return Conflict("Bu koltuk zaten mevcut.");
        if (await db.Seats.CountAsync(x => x.SectionId == sectionId, ct) >= section.Capacity)
            return BadRequest("Bölüm kapasitesine ulaşıldı.");

        var seat = new Seat { SectionId = sectionId, RowName = row, SeatNumber = request.SeatNumber };
        db.Seats.Add(seat);
        await db.SaveChangesAsync(ct);
        return Ok(seat.Id);
    }

    [HttpGet("events")]
    public async Task<ActionResult<List<AdminEventDto>>> Events(CancellationToken ct)
    {
        var events = await db.Events.AsNoTracking().OrderBy(e => e.EventDateUtc)
            .Select(e => new AdminEventDto(e.Id, e.Name, e.Description, e.EventDateUtc, e.IsPublished, e.VenueId))
            .ToListAsync(ct);
        return Ok(events);
    }

    [HttpPost("events")]
    public async Task<IActionResult> CreateEvent(CreateEventFullRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Etkinlik adı zorunludur.");
        if (request.EventDateUtc <= DateTime.UtcNow) return BadRequest("Etkinlik tarihi gelecekte olmalıdır.");
        var venue = await db.Venues.Include(v => v.Sections).ThenInclude(s => s.Seats).SingleOrDefaultAsync(v => v.Id == request.VenueId, ct);
        if (venue is null) return NotFound("Salon bulunamadı.");
        if (request.Sections.Count == 0) return BadRequest("En az bir bölüm seçilmelidir.");

        var ids = request.Sections.Select(x => x.SectionId).Distinct().ToList();
        if (ids.Count != request.Sections.Count || ids.Any(id => venue.Sections.All(s => s.Id != id)))
            return BadRequest("Bölüm seçimi geçersiz.");

        foreach (var x in request.Sections)
        {
            var section = venue.Sections.Single(s => s.Id == x.SectionId);
            if (x.Price < 0 || x.SaleCapacity <= 0 || x.SaleCapacity > section.Capacity)
                return BadRequest($"'{section.Name}' için fiyat veya kapasite geçersiz.");
            if (section.Type == SectionType.Seated && section.Seats.Count != x.SaleCapacity)
                return BadRequest($"'{section.Name}' oturmalı bölümünde satış kapasitesi mevcut koltuk sayısı ({section.Seats.Count}) ile aynı olmalıdır.");
        }

        var ev = new Event { Name = request.Name.Trim(), Description = request.Description.Trim(), EventDateUtc = request.EventDateUtc, VenueId = venue.Id, IsPublished = request.IsPublished };
        db.Events.Add(ev);
        foreach (var x in request.Sections)
        {
            var section = venue.Sections.Single(s => s.Id == x.SectionId);
            var es = new EventSection { Event = ev, SectionId = section.Id, Price = x.Price, SaleCapacity = x.SaleCapacity };
            db.EventSections.Add(es);
            if (section.Type == SectionType.Standing)
                db.StandingInventories.Add(new StandingInventory { EventSection = es });
        }

        await db.SaveChangesAsync(ct);
        var seatedSectionIds = request.Sections.Select(x => x.SectionId).Where(id => venue.Sections.Single(s => s.Id == id).Type == SectionType.Seated).ToList();
        var seats = await db.Seats.Where(s => seatedSectionIds.Contains(s.SectionId)).ToListAsync(ct);
        db.EventSeats.AddRange(seats.Select(s => new EventSeat { EventId = ev.Id, SeatId = s.Id }));
        await db.SaveChangesAsync(ct);
        return Ok(ev.Id);
    }

    [HttpPut("events/{eventId:guid}")]
    public async Task<IActionResult> UpdateEvent(Guid eventId, UpdateEventRequest request, CancellationToken ct)
    {
        var ev = await db.Events.FindAsync([eventId], ct);
        if (ev is null) return NotFound("Etkinlik bulunamadı.");
        if (string.IsNullOrWhiteSpace(request.Name)) return BadRequest("Etkinlik adı zorunludur.");
        if (request.EventDateUtc <= DateTime.UtcNow) return BadRequest("Etkinlik tarihi gelecekte olmalıdır.");
        ev.Name = request.Name.Trim();
        ev.Description = request.Description.Trim();
        ev.EventDateUtc = request.EventDateUtc;
        ev.IsPublished = request.IsPublished;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("discounts")]
    public async Task<ActionResult<DiscountDto>> StudentDiscount(CancellationToken ct)
    {
        var discount = await discountService.GetStudentDiscountAsync(ct);
        return Ok(new DiscountDto(Guid.Empty, "Öğrenci İndirimi", discount.Percentage, true, discount.Active));
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<UserAdminDto>>> Users(CancellationToken ct)
    {
        var users = await db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync(ct);
        var result = new List<UserAdminDto>();
        foreach (var user in users)
            result.Add(new UserAdminDto(user.Id, user.Email ?? "", user.FullName, await userManager.IsInRoleAsync(user, "Student")));
        return Ok(result);
    }

    [HttpPut("users/{userId}/student")]
    public async Task<IActionResult> SetStudent(string userId, bool isStudent, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return NotFound("Kullanıcı bulunamadı.");
        if (isStudent)
        {
            if (!await userManager.IsInRoleAsync(user, "Student")) await userManager.AddToRoleAsync(user, "Student");
        }
        else if (await userManager.IsInRoleAsync(user, "Student")) await userManager.RemoveFromRoleAsync(user, "Student");
        return NoContent();
    }

    [HttpGet("sales")]
    public async Task<IActionResult> Sales(CancellationToken ct)
    {
        var sales = await db.Orders.AsNoTracking().Where(x => x.Status == OrderStatus.Paid)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new { x.Id, x.UserId, x.TotalAmount, x.CreatedAtUtc, TicketCount = x.Tickets.Count })
            .ToListAsync(ct);
        return Ok(sales);
    }
}
