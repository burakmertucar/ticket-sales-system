export type SectionType = 1 | 2;
export interface EventItem { id: string; name: string; description: string; eventDateUtc: string; venueName: string; }
export interface EventDetails { id: string; name: string; description: string; eventDateUtc: string; venueName: string; sections: EventSection[]; }
export interface EventSection { id: string; name: string; type: SectionType; price: number; capacity: number; available: number; }
export interface Seat { eventSeatId: string; sectionId: string; rowName: string; seatNumber: number; status: number; }
export interface AuthResponse { token: string; email: string; role: string; fullName: string; }
export interface SectionAdmin { id: string; name: string; type: SectionType; capacity: number; seatCount: number; }
export interface VenueAdmin { id: string; name: string; address: string; sections: SectionAdmin[]; }
export interface AdminEvent { id: string; name: string; description: string; eventDateUtc: string; isPublished: boolean; venueId: string; }
export interface UserAdmin { id: string; email: string; fullName: string; isStudent: boolean; }
export interface DiscountInfo { id: string; name: string; percentage: number; studentOnly: boolean; isActive: boolean; }
