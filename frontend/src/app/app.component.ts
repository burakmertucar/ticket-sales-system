import { Component, inject } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterLink, RouterOutlet],
  template: `
    <header>
      <a routerLink="/" class="brand">Ticket Sales</a>
      <nav>
        @if (auth.isLoggedIn()) {
          <a routerLink="/tickets">Biletlerim</a>
          @if (auth.isAdmin()) { <a routerLink="/admin">Admin</a> }
          <button (click)="logout()">Çıkış</button>
        } @else {
          <a routerLink="/login">Giriş</a>
        }
      </nav>
    </header>
    <main><router-outlet /></main>
  `
})
export class AppComponent {
  auth = inject(AuthService);
  logout() { this.auth.logout(); location.href = '/'; }
}
