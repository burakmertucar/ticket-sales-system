import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { ApiService } from './api.service';

@Component({
  standalone: true,
  imports: [RouterLink, DatePipe, CurrencyPipe],
  template: `
    <h1>Etkinlikler</h1>
    <section class="grid">
      @for (e of events; track e.id) {
        <article class="card">
          <h2>{{ e.name }}</h2>
          <p>{{ e.description }}</p>
          <p>{{ e.eventDateUtc | date:'dd.MM.yyyy HH:mm' }}</p>
          <p>{{ e.venueName }}</p>
          <a [routerLink]="['/event', e.id]" class="button">Detay</a>
        </article>
      } @empty { <p>Yayınlanmış etkinlik bulunamadı.</p> }
    </section>
  `
})
export class HomeComponent {
  private api = inject(ApiService);
  events: any[] = [];
  ngOnInit() { this.api.events().subscribe({ next: x => this.events = x, error: e => console.error(e) }); }
}
