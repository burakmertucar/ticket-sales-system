import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from './api.service';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  imports: [FormsModule],
  template: `
    <div class="form card">
      <h1>Kayıt Ol</h1>
      <input [(ngModel)]="fullName" placeholder="Ad Soyad">
      <input [(ngModel)]="email" type="email" placeholder="E-posta">
      <input [(ngModel)]="password" type="password" placeholder="Şifre (en az 6 karakter, rakam içermeli)">
      <button class="button" (click)="register()">Kayıt Ol</button>
      @if(message){<p>{{message}}</p>}
    </div>
  `
})
export class RegisterComponent {
  private api = inject(ApiService); private auth = inject(AuthService); private router = inject(Router);
  fullName=''; email=''; password=''; message='';
  register() {
    this.api.register(this.email, this.password, this.fullName).subscribe({
      next: x => { this.auth.save(x); this.router.navigateByUrl('/'); },
      error: e => this.message = Array.isArray(e.error) ? e.error.join(', ') : (e.error?.message ?? e.error ?? 'Kayıt başarısız.')
    });
  }
}
