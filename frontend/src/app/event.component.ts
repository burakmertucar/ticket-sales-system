import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { ApiService } from './api.service';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  imports: [DatePipe, CurrencyPipe],
  template: `
    @if (event) {
      <h1>{{event.name}}</h1>
      <p>{{event.description}}</p>
      <p>{{event.eventDateUtc | date:'dd.MM.yyyy HH:mm'}} - {{event.venueName}}</p>

      @for (section of event.sections; track section.id) {
        <div class="section">
          <h2>{{section.name}}</h2>
          <p>{{section.price | currency:'TRY':'symbol-narrow':'1.2-2'}} · Kalan: {{section.available}}</p>

          @if (section.type === 1) {
            <div class="seats">
              @for (seat of seatsFor(section.id); track seat.eventSeatId) {
                <button
                  [disabled]="seat.status !== 1"
                  [class.selected]="selected.includes(seat.eventSeatId)"
                  (click)="toggle(seat.eventSeatId)">
                  {{seat.rowName}}-{{seat.seatNumber}}
                </button>
              }
            </div>
          } @else {
            <input type="number" min="0" [max]="section.available"
              [value]="standing[section.id] || 0"
              (input)="setStanding(section.id, $any($event.target).value)">
          }
        </div>
      }

      <button class="button" (click)="reserve()">5 Dakika Rezerve Et</button>
      @if (reservationId) { <p>Rezervasyon süresi: {{ secondsLeft }} saniye</p><button class="button" (click)="checkout()">Mock Ödeme ile Satın Al</button> }
      @if (message) { <p class="message">{{message}}</p> }
    }
  `
})
export class EventComponent {
  private api = inject(ApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private auth = inject(AuthService);
  event: any;
  seats: any[] = [];
  selected: string[] = [];
  standing: Record<string, number> = {};
  message = '';
  reservationId: string | null = null;
  secondsLeft = 0;
  private timer?: ReturnType<typeof setInterval>;

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.api.event(id).subscribe(x => {
      this.event = x;
      this.api.seats(id).subscribe(s => this.seats = s);
    });
  }
  seatsFor(sectionId: string) {
    return this.seats.filter(s => {
      const section = this.event.sections.find((x: any) => x.id === sectionId);
      return section && s.sectionId === sectionId;
    });
  }
  toggle(id: string) {
    this.selected = this.selected.includes(id) ? this.selected.filter(x => x !== id) : [...this.selected, id];
  }
  setStanding(sectionId: string, value: string) { this.standing[sectionId] = Math.max(0, Number(value) || 0); }
  reserve() {
    if (!this.auth.isLoggedIn()) { this.router.navigateByUrl('/login'); return; }
    const standingItems = Object.entries(this.standing).filter(([, q]) => q > 0).map(([eventSectionId, quantity]) => ({ eventSectionId, quantity }));
    this.api.reserve({ eventId: this.event.id, eventSeatIds: this.selected, standingItems }).subscribe({
      next: r => { this.reservationId = r.reservationId; this.startTimer(r.expiresAtUtc); this.message = `Rezervasyon oluşturuldu. Tutar: ${r.totalAmount} TL`; },
      error: e => this.message = e.error?.message ?? e.error ?? 'Rezervasyon oluşturulamadı.'
    });
  }
  startTimer(expiresAt: string) {
    if (this.timer) clearInterval(this.timer);
    const end = new Date(expiresAt).getTime();
    const tick = () => { this.secondsLeft = Math.max(0, Math.floor((end - Date.now()) / 1000)); if (this.secondsLeft === 0 && this.timer) clearInterval(this.timer); };
    tick(); this.timer = setInterval(tick, 1000);
  }
  checkout() {
    if (!this.reservationId) return;
    this.api.checkout(this.reservationId, true).subscribe({
      next: r => { this.message = `Satın alma başarılı. ${r.tickets.length} bilet oluşturuldu.`; this.reservationId = null; this.secondsLeft = 0; },
      error: e => this.message = e.error?.message ?? e.error ?? 'Ödeme başarısız.'
    });
  }
  ngOnDestroy() { if (this.timer) clearInterval(this.timer); }
}
