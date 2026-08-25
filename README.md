# Ticket Sales System

Etkinlik ve bilet satış uygulaması. Proje, şartnamede istenen çekirdek etkinlik, salon, koltuk/ayakta alan, rezervasyon ve bilet satış akışlarını içerir.

## Teknolojiler

- ASP.NET Core 8 Web API
- Entity Framework Core + SQL Server
- Angular 19 / TypeScript
- ASP.NET Core Identity + JWT
- Repository Pattern

## Roller

- **Admin:** salon, bölüm, koltuk ve etkinlik yönetimi; etkinlik düzenleme; kullanıcıların öğrenci durumunu yönetme; satışları görüntüleme.
- **User:** etkinlikleri listeleme, detay görüntüleme, koltuk/ayakta alan seçme, 5 dakikalık rezervasyon ve mock ödeme ile satın alma.
- **Student:** User yetkilerine ek olarak öğrenci indirimi alır. Student rolü admin tarafından atanır.

## Kritik satış akışı

1. Kullanıcı etkinlik ve bilet seçer.
2. Rezervasyon Serializable transaction içinde oluşturulur.
3. Seçilen koltuklar veya ayakta kapasite en fazla 5 dakika tutulur.
4. Süresi dolan rezervasyonlar background worker tarafından otomatik serbest bırakılır.
5. Checkout sırasında rezervasyon, kullanıcı ve hold süresi tekrar doğrulanır.
6. Başarılı mock ödeme sonrası koltuklar satıldı durumuna geçer ve biletler oluşturulur.
7. Veritabanındaki unique index ve transaction kontrolleri aynı koltuğun çift satılmasını önlemeye yardımcı olur.

## İndirim

Öğrenci indirimi `appsettings.json` içindeki `Discounts:StudentPercentage` değeriyle yapılandırılır ve varsayılan olarak **%10**'dur. Student rolündeki kullanıcıların rezervasyon fiyatına otomatik uygulanır. Böylece ileride farklı indirim türleri ayrı bir politika/servis olarak genişletilebilir.

## Çalıştırma

### Backend

1. `src/TicketSalesSystem.API/appsettings.json` içindeki SQL Server bağlantısını kontrol edin.
2. Visual Studio veya .NET 8 SDK ile `TicketSalesSystem.sln` dosyasını açın.
3. API projesini çalıştırın.
4. Swagger: `https://localhost:xxxx/swagger`

İlk çalıştırmada demo roller, admin hesabı ve demo etkinlik verileri otomatik oluşturulur.

Demo admin:
- Email: `admin@tickets.local`
- Password: `Admin123!`

> Geliştirme ortamında mevcut eski veritabanı şeması kullanılıyorsa veritabanını temizleyip yeniden oluşturmak gerekebilir. Production ortamında migration kullanılmalıdır.

### Frontend

`frontend` klasöründe:

```bash
npm install
npm start
```

Frontend varsayılan olarak `http://localhost:4200` üzerinde açılır.

> API adresi `frontend/src/app/api.service.ts` içinde tanımlıdır. Visual Studio'da API hangi portta çalışıyorsa frontend'deki adresi buna göre güncelleyin.

## Mock ödeme

Gerçek ödeme entegrasyonu bu sürümde kapsam dışıdır. Checkout endpoint'i mock ödeme kullanır; Swagger ve Angular üzerinden başarılı/başarısız ödeme senaryosu test edilebilir.
