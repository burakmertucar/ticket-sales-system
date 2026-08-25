using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Application;
using TicketSalesSystem.Domain;

namespace TicketSalesSystem.Infrastructure;

public class ApplicationDbContext : IdentityDbContext<AppUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventSection> EventSections => Set<EventSection>();
    public DbSet<EventSeat> EventSeats => Set<EventSeat>();
    public DbSet<StandingInventory> StandingInventories => Set<StandingInventory>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationItem> ReservationItems => Set<ReservationItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Venue>().Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Entity<Section>().Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Entity<Section>().HasIndex(x => new { x.VenueId, x.Name }).IsUnique();
        b.Entity<Seat>().HasIndex(x => new { x.SectionId, x.RowName, x.SeatNumber }).IsUnique();

        b.Entity<Event>().Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Entity<EventSection>().Property(x => x.Price).HasPrecision(18, 2);
        b.Entity<EventSection>().HasIndex(x => new { x.EventId, x.SectionId }).IsUnique();
        b.Entity<EventSection>()
    .HasOne(x => x.Section)
    .WithMany()
    .HasForeignKey(x => x.SectionId)
    .OnDelete(DeleteBehavior.Restrict);

        b.Entity<EventSeat>().HasIndex(x => new { x.EventId, x.SeatId }).IsUnique();
        b.Entity<EventSeat>().HasOne(x => x.Event).WithMany(x => x.EventSeats).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<EventSeat>().HasOne(x => x.Seat).WithMany().HasForeignKey(x => x.SeatId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<StandingInventory>().HasIndex(x => x.EventSectionId).IsUnique();
        b.Entity<Reservation>().Property(x => x.TotalAmount).HasPrecision(18, 2);
        b.Entity<ReservationItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        b.Entity<Order>().Property(x => x.TotalAmount).HasPrecision(18, 2);
        b.Entity<Ticket>().Property(x => x.FinalPrice).HasPrecision(18, 2);
        b.Entity<Ticket>().HasIndex(x => new { x.EventId, x.SeatId }).IsUnique().HasFilter("[SeatId] IS NOT NULL");
    }
}
