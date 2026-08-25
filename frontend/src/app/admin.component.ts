import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { ApiService } from './api.service';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  imports: [FormsModule, DatePipe],
  template: `
    <h1>Admin Paneli</h1>
    @if(message){<p class="message">{{message}}</p>}

    <div class="admin-grid">
      <section class="card">
        <h2>Salon Oluştur</h2>
        <input [(ngModel)]="venueName" placeholder="Salon adı">
        <input [(ngModel)]="venueAddress" placeholder="Adres">
        <button class="button" (click)="createVenue()">Oluştur</button>
      </section>

      <section class="card">
        <h2>Bölüm Oluştur</h2>
        <select [(ngModel)]="sectionVenueId"><option value="">Salon seç</option>@for(v of venues; track v.id){<option [value]="v.id">{{v.name}}</option>}</select>
        <input [(ngModel)]="sectionName" placeholder="Bölüm adı">
        <select [(ngModel)]="sectionType"><option [ngValue]="1">Oturmalı</option><option [ngValue]="2">Ayakta</option></select>
        <input [(ngModel)]="sectionCapacity" type="number" min="1" placeholder="Kapasite">
        <button class="button" (click)="createSection()">Bölüm Ekle</button>
      </section>

      <section class="card">
        <h2>Koltuk Ekle</h2>
        <select [(ngModel)]="seatSectionId"><option value="">Oturmalı bölüm seç</option>@for(v of venues; track v.id){@for(s of v.sections; track s.id){@if(s.type===1){<option [value]="s.id">{{v.name}} / {{s.name}}</option>}}}</select>
        <input [(ngModel)]="seatRow" placeholder="Sıra (A)">
        <input [(ngModel)]="seatNumber" type="number" min="1" placeholder="Koltuk no">
        <button class="button" (click)="createSeat()">Koltuk Ekle</button>
      </section>

      <section class="card wide">
        <h2>Etkinlik Oluştur</h2>
        <input [(ngModel)]="eventName" placeholder="Etkinlik adı">
        <textarea [(ngModel)]="eventDescription" placeholder="Açıklama"></textarea>
        <input [(ngModel)]="eventDate" type="datetime-local">
        <select [(ngModel)]="eventVenueId"><option value="">Salon seç</option>@for(v of venues; track v.id){<option [value]="v.id">{{v.name}}</option>}</select>
        <div class="chips">@for(s of selectedSections; track s.id){<span class="chip">{{s.name}} <button type="button" (click)="removeSection(s.id)">×</button></span>}</div>
        @if(selectedVenue){
          <div class="section-picker">@for(s of selectedVenue.sections; track s.id){
            <button type="button" class="outline" (click)="toggleSection(s)">{{s.name}} · {{s.type===1 ? 'Oturmalı' : 'Ayakta'}} · {{s.capacity}}</button>
          }}</div>
        }
        @for(s of selectedSections; track s.id){
          <div class="inline-form"><strong>{{s.name}}</strong><input [(ngModel)]="sectionPrices[s.id]" type="number" min="0" placeholder="Fiyat"><input [(ngModel)]="sectionCaps[s.id]" type="number" min="1" [max]="s.capacity" placeholder="Satış kapasitesi"></div>
        }
        <label class="check"><input type="checkbox" [(ngModel)]="eventPublished"> Yayında</label>
        <button class="button" (click)="createEvent()">Etkinlik Oluştur</button>
      </section>
    </div>

    <section class="card">
      <h2>Etkinlik Düzenle</h2>
      @for(e of events; track e.id){
        <div class="edit-row">
          <input [(ngModel)]="e.name">
          <input [(ngModel)]="e.description">
          <input [ngModel]="toLocal(e.eventDateUtc)" (ngModelChange)="e.eventDateUtc=$event" type="datetime-local">
          <label class="check"><input type="checkbox" [(ngModel)]="e.isPublished"> Yayında</label>
          <button class="button" (click)="updateEvent(e)">Kaydet</button>
        </div>
      } @empty { <p>Etkinlik yok.</p> }
    </section>

    <section class="card">
      <h2>Öğrenci İndirimi</h2>
      @if(discount){<p>{{discount.name}}: <strong>%{{discount.percentage}}</strong></p><p class="muted">Öğrenci rolündeki kullanıcılara rezervasyon sırasında otomatik uygulanır.</p>}
    </section>

    <section class="card">
      <h2>Kullanıcılar</h2>
      @for(u of users; track u.id){<div class="edit-row"><span><strong>{{u.fullName}}</strong> · {{u.email}}</span><label class="check"><input type="checkbox" [checked]="u.isStudent" (change)="setStudent(u)"> Öğrenci</label></div>}
    </section>

    <section class="card">
      <h2>Satışlar</h2>
      @for(s of sales; track s.id){<p>{{s.totalAmount}} TL · {{s.ticketCount}} bilet · {{s.createdAtUtc | date:'dd.MM.yyyy HH:mm'}}</p>} @empty {<p>Henüz satış yok.</p>}
    </section>
  `
})
export class AdminComponent {
  private api = inject(ApiService); private auth = inject(AuthService);
  venues: any[]=[]; events: any[]=[]; users: any[]=[]; sales:any[]=[]; discount:any; message='';
  venueName=''; venueAddress=''; sectionVenueId=''; sectionName=''; sectionType=1; sectionCapacity=1;
  seatSectionId=''; seatRow='A'; seatNumber=1;
  eventName=''; eventDescription=''; eventDate=''; eventVenueId=''; eventPublished=true;
  selectedSections:any[]=[]; sectionPrices:Record<string,number>={}; sectionCaps:Record<string,number>={};

  ngOnInit(){ if(!this.auth.isAdmin()){this.message='Admin yetkisi gerekli.';return;} this.refresh(); }
  refresh(){ this.api.venues().subscribe({next:x=>this.venues=x,error:this.showError}); this.api.adminEvents().subscribe({next:x=>this.events=x,error:this.showError}); this.api.users().subscribe({next:x=>this.users=x,error:this.showError}); this.api.sales().subscribe({next:x=>this.sales=x,error:this.showError}); this.api.discount().subscribe({next:x=>this.discount=x,error:this.showError}); }
  get selectedVenue(){ return this.venues.find(v=>v.id===this.eventVenueId); }
  createVenue(){ if(!this.venueName.trim()) return this.message='Salon adı gerekli.'; this.api.createVenue(this.venueName,this.venueAddress).subscribe({next:()=>{this.message='Salon oluşturuldu.';this.venueName='';this.venueAddress='';this.refresh();},error:this.showError}); }
  createSection(){ this.api.createSection(this.sectionVenueId,this.sectionName,this.sectionType,this.sectionCapacity).subscribe({next:()=>{this.message='Bölüm oluşturuldu.';this.refresh();},error:this.showError}); }
  createSeat(){ this.api.createSeat(this.seatSectionId,this.seatRow,this.seatNumber).subscribe({next:()=>{this.message='Koltuk oluşturuldu.';this.refresh();},error:this.showError}); }
  toggleSection(s:any){ if(this.selectedSections.some(x=>x.id===s.id)) this.removeSection(s.id); else {this.selectedSections=[...this.selectedSections,s];this.sectionPrices[s.id]=0;this.sectionCaps[s.id]=s.capacity;} }
  removeSection(id:string){this.selectedSections=this.selectedSections.filter(x=>x.id!==id);delete this.sectionPrices[id];delete this.sectionCaps[id];}
  createEvent(){
    const sections=this.selectedSections.map(s=>({sectionId:s.id,price:Number(this.sectionPrices[s.id]||0),saleCapacity:Number(this.sectionCaps[s.id]||0)}));
    this.api.createEvent({name:this.eventName,description:this.eventDescription,eventDateUtc:new Date(this.eventDate).toISOString(),venueId:this.eventVenueId,isPublished:this.eventPublished,sections}).subscribe({next:()=>{this.message='Etkinlik oluşturuldu.';this.selectedSections=[];this.refresh();},error:this.showError});
  }
  updateEvent(e:any){ this.api.updateEvent(e.id,{name:e.name,description:e.description,eventDateUtc:new Date(e.eventDateUtc).toISOString(),isPublished:e.isPublished}).subscribe({next:()=>this.message='Etkinlik güncellendi.',error:this.showError}); }
  toLocal(v:string){const d=new Date(v);const pad=(n:number)=>String(n).padStart(2,'0');return `${d.getFullYear()}-${pad(d.getMonth()+1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;}
  setStudent(u:any){this.api.setStudent(u.id,!u.isStudent).subscribe({next:()=>{u.isStudent=!u.isStudent;this.message='Öğrenci durumu güncellendi.'},error:this.showError});}
  showError=(e:any)=>{this.message=e?.error?.message??e?.error??'İşlem başarısız.';}
}
