import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService } from './api.service';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <div class="form card">
      <h1>Giriş</h1>
      <input [(ngModel)]="email" type="email" placeholder="E-posta">
      <input [(ngModel)]="password" type="password" placeholder="Şifre">
      <button class="button" (click)="login()">Giriş Yap</button>
      <a routerLink="/register">Hesabın yok mu? Kayıt ol</a>
      @if(message){<p>{{message}}</p>}
    </div>
  `
})
export class LoginComponent {
  private api = inject(ApiService); private auth = inject(AuthService); private router = inject(Router);
  email = ''; password = ''; message = '';
  login() {
    this.api.login(this.email, this.password).subscribe({
      next: x => { this.auth.save(x); this.router.navigateByUrl('/'); },
      error: e => this.message = e.error ?? 'Giriş başarısız.'
    });
  }
}
