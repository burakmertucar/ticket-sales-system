using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Domain;

namespace TicketSalesSystem.Application;

public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<T?> GetAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Remove(T entity);
}

public interface IApplicationDbContext
{
    DbSet<Venue> Venues { get; }
    DbSet<Section> Sections { get; }
    DbSet<Seat> Seats { get; }
    DbSet<Event> Events { get; }
    DbSet<EventSection> EventSections { get; }
    DbSet<EventSeat> EventSeats { get; }
    DbSet<StandingInventory> StandingInventories { get; }
    DbSet<Reservation> Reservations { get; }
    DbSet<ReservationItem> ReservationItems { get; }
    DbSet<Order> Orders { get; }
    DbSet<Ticket> Tickets { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public interface ITokenService
{
    string CreateToken(string userId, string email, string fullName, string role);
}

public interface IPaymentService
{
    Task<bool> PayAsync(decimal amount, bool shouldSucceed, CancellationToken ct = default);
}

public interface IDiscountService
{
    Task<decimal> ApplyAsync(string userId, decimal basePrice, CancellationToken ct = default);
    Task<DiscountInfo> GetStudentDiscountAsync(CancellationToken ct = default);
}

public interface IReservationService
{
    Task<ReservationResponse> CreateAsync(string userId, ReservationRequest request, CancellationToken ct);
    Task ExpireReservationsAsync(CancellationToken ct);
}

public class AppException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
