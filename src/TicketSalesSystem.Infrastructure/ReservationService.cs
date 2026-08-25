using System.Data;
using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Application;
using TicketSalesSystem.Domain;

namespace TicketSalesSystem.Infrastructure;

public class ReservationService(ApplicationDbContext db, IDiscountService discountService) : IReservationService
{
    private static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(5);

    public async Task<ReservationResponse> CreateAsync(string userId, ReservationRequest request, CancellationToken ct)
    {
        if (request.EventSeatIds.Count == 0 && request.StandingItems.Count == 0)
            throw new AppException("En az bir bilet seçmelisiniz.");

        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var now = DateTime.UtcNow;
        var expires = now.Add(HoldDuration);

        var ev = await db.Events.Include(e => e.EventSections).ThenInclude(es => es.Section)
            .SingleOrDefaultAsync(e => e.Id == request.EventId && e.IsPublished, ct)
            ?? throw new AppException("Etkinlik bulunamadı.", 404);

        var reservation = new Reservation { UserId = userId, EventId = ev.Id, CreatedAtUtc = now, ExpiresAtUtc = expires };

        if (request.EventSeatIds.Count > 0)
        {
            var eventSeats = await db.EventSeats
                .Include(x => x.Seat)
                .Where(x => x.EventId == ev.Id && request.EventSeatIds.Contains(x.Id))
                .ToListAsync(ct);

            if (eventSeats.Count != request.EventSeatIds.Distinct().Count())
                throw new AppException("Geçersiz koltuk seçimi.");

            foreach (var es in eventSeats)
            {
                if (es.Status == InventoryStatus.Held && es.HeldUntilUtc <= now)
                {
                    es.Status = InventoryStatus.Available;
                    es.ReservationId = null;
                    es.HeldUntilUtc = null;
                }
                if (es.Status != InventoryStatus.Available)
                    throw new AppException($"Koltuk {es.Seat!.RowName}-{es.Seat.SeatNumber} artık müsait değil.");

                var section = await db.Sections.SingleAsync(s => s.Id == es.Seat!.SectionId, ct);
                var eventSection = ev.EventSections.SingleOrDefault(x => x.SectionId == section.Id)
                    ?? throw new AppException("Koltuk bu etkinlikte satışa açık değil.");

                var finalPrice = await discountService.ApplyAsync(userId, eventSection.Price, ct);
                es.Status = InventoryStatus.Held;
                es.ReservationId = reservation.Id;
                es.HeldUntilUtc = expires;
                reservation.Items.Add(new ReservationItem
                {
                    ReservationId = reservation.Id,
                    EventSectionId = eventSection.Id,
                    EventSeatId = es.Id,
                    Quantity = 1,
                    UnitPrice = finalPrice
                });
                reservation.TotalAmount += finalPrice;
            }
        }

        foreach (var standing in request.StandingItems)
        {
            if (standing.Quantity <= 0) throw new AppException("Bilet adedi geçersiz.");
            var es = ev.EventSections.SingleOrDefault(x => x.Id == standing.EventSectionId && x.Section!.Type == SectionType.Standing)
                ?? throw new AppException("Ayakta bölüm bulunamadı.");

            var inv = await db.StandingInventories.SingleAsync(x => x.EventSectionId == es.Id, ct);
            var available = es.SaleCapacity - inv.SoldQuantity - inv.HeldQuantity;
            if (standing.Quantity > available)
                throw new AppException("Yeterli ayakta alan kapasitesi yok.");

            var finalPrice = await discountService.ApplyAsync(userId, es.Price, ct);
            inv.HeldQuantity += standing.Quantity;
            reservation.Items.Add(new ReservationItem
            {
                ReservationId = reservation.Id,
                EventSectionId = es.Id,
                Quantity = standing.Quantity,
                UnitPrice = finalPrice
            });
            reservation.TotalAmount += finalPrice * standing.Quantity;
        }

        await db.Reservations.AddAsync(reservation, ct);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return new ReservationResponse(reservation.Id, expires, reservation.TotalAmount);
    }

    public async Task ExpireReservationsAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var expired = await db.Reservations.Include(r => r.Items)
            .Where(r => r.Status == ReservationStatus.Active && r.ExpiresAtUtc <= now)
            .ToListAsync(ct);

        if (expired.Count == 0) return;

        foreach (var r in expired)
        {
            foreach (var item in r.Items)
            {
                if (item.EventSeatId.HasValue)
                {
                    var seat = await db.EventSeats.SingleOrDefaultAsync(x => x.Id == item.EventSeatId, ct);
                    if (seat is not null && seat.Status == InventoryStatus.Held && seat.ReservationId == r.Id)
                    {
                        seat.Status = InventoryStatus.Available;
                        seat.ReservationId = null;
                        seat.HeldUntilUtc = null;
                    }
                }
                else
                {
                    var inv = await db.StandingInventories.SingleAsync(x => x.EventSectionId == item.EventSectionId, ct);
                    inv.HeldQuantity = Math.Max(0, inv.HeldQuantity - item.Quantity);
                }
            }
            r.Status = ReservationStatus.Expired;
        }
        await db.SaveChangesAsync(ct);
    }
}
