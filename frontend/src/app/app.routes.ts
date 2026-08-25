import { Routes } from '@angular/router';
import { HomeComponent } from './home.component';
import { EventComponent } from './event.component';
import { LoginComponent } from './login.component';
import { TicketsComponent } from './tickets.component';
import { RegisterComponent } from './register.component';
import { AdminComponent } from './admin.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'event/:id', component: EventComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'tickets', component: TicketsComponent },
  { path: 'admin', component: AdminComponent },
  { path: '**', redirectTo: '' }
];
