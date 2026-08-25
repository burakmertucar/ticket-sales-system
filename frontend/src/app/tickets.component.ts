import { Component, inject } from '@angular/core';
import { ApiService } from './api.service';
import { CurrencyPipe } from '@angular/common';

@Component({
  standalone: true,
  imports: [CurrencyPipe],
  template: `
    <h1>Biletlerim</h1>
    @for(ticket of tickets; track ticket.ticketNumber) {
      <article class="card">
        <strong>{{ticket.ticketNumber}}</strong>
        <p>Etkinlik: {{ticket.eventId}}</p>
        <p>{{ticket.finalPrice | currency:'TRY':'symbol-narrow':'1.2-2'}}</p>
      </article>
    } @empty { <p>Henüz biletiniz yok.</p> }
  `
})
export class TicketsComponent {
  private api = inject(ApiService);
  tickets: any[] = [];
  ngOnInit() { this.api.tickets().subscribe(x => this.tickets = x); }
}
