import { Injectable } from '@angular/core';
import { AuthResponse } from './models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  save(data: AuthResponse) { localStorage.setItem('auth', JSON.stringify(data)); }
  get(): AuthResponse | null { const raw = localStorage.getItem('auth'); return raw ? JSON.parse(raw) : null; }
  token() { return this.get()?.token ?? null; }
  logout() { localStorage.removeItem('auth'); }
  isLoggedIn() { return !!this.token(); }
  isAdmin() { return this.get()?.role === 'Admin'; }
}
