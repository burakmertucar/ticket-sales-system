namespace TicketSalesSystem.Domain;

public enum SectionType { Seated = 1, Standing = 2 }
public enum ReservationStatus { Active = 1, Completed = 2, Expired = 3, Cancelled = 4 }
public enum OrderStatus { Pending = 1, Paid = 2, Failed = 3, Cancelled = 4 }
public enum InventoryStatus { Available = 1, Held = 2, Sold = 3 }

public class Venue
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public ICollection<Section> Sections { get; set; } = new List<Section>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
public class Section
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VenueId { get; set; }
    public string Name { get; set; } = "";
    public SectionType Type { get; set; }
    public int Capacity { get; set; }
    public Venue? Venue { get; set; }
    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<EventSection> EventSections { get; set; } = new List<EventSection>();
}
public class Seat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SectionId { get; set; }
    public string RowName { get; set; } = "";
    public int SeatNumber { get; set; }
    public Section? Section { get; set; }
}
public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VenueId { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime EventDateUtc { get; set; }
    public bool IsPublished { get; set; }
    public Venue? Venue { get; set; }
    public ICollection<EventSection> EventSections { get; set; } = new List<EventSection>();
    public ICollection<EventSeat> EventSeats { get; set; } = new List<EventSeat>();
}
public class EventSection
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid SectionId { get; set; }
    public decimal Price { get; set; }
    public int SaleCapacity { get; set; }
    public Event? Event { get; set; }
    public Section? Section { get; set; }
    public StandingInventory? StandingInventory { get; set; }
}
public class EventSeat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid SeatId { get; set; }
    public InventoryStatus Status { get; set; } = InventoryStatus.Available;
    public Guid? ReservationId { get; set; }
    public DateTime? HeldUntilUtc { get; set; }
    public Event? Event { get; set; }
    public Seat? Seat { get; set; }
}
public class StandingInventory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventSectionId { get; set; }
    public int SoldQuantity { get; set; }
    public int HeldQuantity { get; set; }
    public EventSection? EventSection { get; set; }
}
public class Reservation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "";
    public Guid EventId { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; }
    public decimal TotalAmount { get; set; }
    public ICollection<ReservationItem> Items { get; set; } = new List<ReservationItem>();
}
public class ReservationItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ReservationId { get; set; }
    public Guid EventSectionId { get; set; }
    public Guid? EventSeatId { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
}
public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = "";
    public Guid ReservationId { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TicketNumber { get; set; } = Guid.NewGuid().ToString("N").ToUpperInvariant();
    public Guid OrderId { get; set; }
    public Guid EventId { get; set; }
    public Guid EventSectionId { get; set; }
    public Guid? SeatId { get; set; }
    public decimal FinalPrice { get; set; }
    public Order? Order { get; set; }
}
public class Discount
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public decimal Percentage { get; set; }
    public bool IsActive { get; set; } = true;
    public bool StudentOnly { get; set; }
}
