import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { EventDetails, EventItem, Seat, AuthResponse, VenueAdmin, AdminEvent, UserAdmin, DiscountInfo } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  readonly base = 'https://localhost:5001/api';

  events() { return this.http.get<EventItem[]>(`${this.base}/events`); }
  event(id: string) { return this.http.get<EventDetails>(`${this.base}/events/${id}`); }
  seats(id: string) { return this.http.get<Seat[]>(`${this.base}/events/${id}/seats`); }
  login(email: string, password: string) { return this.http.post<AuthResponse>(`${this.base}/auth/login`, { email, password }); }
  register(email: string, password: string, fullName: string) { return this.http.post<AuthResponse>(`${this.base}/auth/register`, { email, password, fullName }); }
  reserve(payload: unknown) { return this.http.post<any>(`${this.base}/reservations`, payload); }
  checkout(reservationId: string, paymentSucceeds = true) { return this.http.post<any>(`${this.base}/orders/checkout`, { reservationId, paymentSucceeds }); }
  tickets() { return this.http.get<any[]>(`${this.base}/orders/my-tickets`); }

  venues() { return this.http.get<VenueAdmin[]>(`${this.base}/admin/venues`); }
  createVenue(name: string, address: string) { return this.http.post<string>(`${this.base}/admin/venues`, { name, address }); }
  createSection(venueId: string, name: string, type: number, capacity: number) { return this.http.post<string>(`${this.base}/admin/venues/${venueId}/sections`, { name, type, capacity }); }
  createSeat(sectionId: string, rowName: string, seatNumber: number) { return this.http.post<string>(`${this.base}/admin/sections/${sectionId}/seats`, { rowName, seatNumber }); }
  adminEvents() { return this.http.get<AdminEvent[]>(`${this.base}/admin/events`); }
  createEvent(payload: unknown) { return this.http.post<string>(`${this.base}/admin/events`, payload); }
  updateEvent(id: string, payload: unknown) { return this.http.put<void>(`${this.base}/admin/events/${id}`, payload); }
  sales() { return this.http.get<any[]>(`${this.base}/admin/sales`); }
  users() { return this.http.get<UserAdmin[]>(`${this.base}/admin/users`); }
  setStudent(userId: string, isStudent: boolean) { return this.http.put<void>(`${this.base}/admin/users/${userId}/student?isStudent=${isStudent}`, {}); }
  discount() { return this.http.get<DiscountInfo>(`${this.base}/admin/discounts`); }
}
