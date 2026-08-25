using TicketSalesSystem.Domain;

namespace TicketSalesSystem.Application;

public record RegisterRequest(string Email, string Password, string FullName);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Email, string Role, string FullName);

public record CreateVenueRequest(string Name, string Address);
public record CreateSectionRequest(string Name, SectionType Type, int Capacity);
public record CreateSeatRequest(string RowName, int SeatNumber);
public record CreateEventRequest(string Name, string Description, DateTime EventDateUtc, Guid VenueId, bool IsPublished);
public record EventSectionRequest(Guid SectionId, decimal Price, int SaleCapacity);
public record CreateEventFullRequest(string Name, string Description, DateTime EventDateUtc, Guid VenueId, bool IsPublished, List<EventSectionRequest> Sections);
public record UpdateEventRequest(string Name, string Description, DateTime EventDateUtc, bool IsPublished);
public record VenueAdminDto(Guid Id, string Name, string Address, List<SectionAdminDto> Sections);
public record SectionAdminDto(Guid Id, string Name, SectionType Type, int Capacity, int SeatCount);
public record AdminEventDto(Guid Id, string Name, string Description, DateTime EventDateUtc, bool IsPublished, Guid VenueId);
public record DiscountDto(Guid Id, string Name, decimal Percentage, bool StudentOnly, bool IsActive);
public record DiscountInfo(decimal Percentage, bool Active);
public record UserAdminDto(string Id, string Email, string FullName, bool IsStudent);
public record StudentDiscountOptions(decimal Percentage = 10);

public record ReservationRequest(Guid EventId, List<Guid> EventSeatIds, List<StandingItemRequest> StandingItems);
public record StandingItemRequest(Guid EventSectionId, int Quantity);
public record CheckoutRequest(Guid ReservationId, bool PaymentSucceeds);

public record EventListItem(Guid Id, string Name, string Description, DateTime EventDateUtc, string VenueName);
public record EventDetails(Guid Id, string Name, string Description, DateTime EventDateUtc, string VenueName, List<EventSectionDto> Sections);
public record EventSectionDto(Guid Id, string Name, SectionType Type, decimal Price, int Capacity, int Available);
public record SeatDto(Guid EventSeatId, Guid SectionId, string RowName, int SeatNumber, InventoryStatus Status);
public record ReservationResponse(Guid ReservationId, DateTime ExpiresAtUtc, decimal TotalAmount);
public record TicketDto(string TicketNumber, Guid EventId, Guid? SeatId, decimal FinalPrice);
public record OrderResponse(Guid OrderId, decimal TotalAmount, List<TicketDto> Tickets);
