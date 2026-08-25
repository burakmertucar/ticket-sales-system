# Bilet Satış Sistemi - Proje Planı

## Amaç
Kullanıcıların etkinlikleri görüntüleyip bilet alabildiği, adminlerin salon, etkinlik, kapasite ve fiyat yönetebildiği bir web uygulaması geliştirmek.

## Teknolojiler
- ASP.NET Core Web API / C#
- Entity Framework Core / SQL Server
- Angular / TypeScript
- JWT Authentication
- Git / GitHub

## Fazlar
1. Proje kurulumu ve veritabanı
2. Kullanıcı kayıt, giriş ve roller
3. Salon, bölüm ve koltuk yönetimi
4. Etkinlik ve fiyatlandırma
5. 5 dakikalık rezervasyon ve çift satış önleme
6. Mock ödeme, sipariş ve bilet
7. Angular arayüzü
8. Test ve dokümantasyon

## Kritik Rezervasyon Yaklaşımı
Koltuklar etkinlik bazında envanter kayıtlarıyla takip edilir. Rezervasyon sırasında Serializable transaction kullanılır. Koltuk Available durumundan Held durumuna geçirilir ve 5 dakikalık `HeldUntilUtc` zamanı tutulur. Süresi dolan kayıtlar background worker tarafından temizlenir ve kritik işlemlerde süre tekrar kontrol edilir. Ayakta alanlarda aynı mantık bölüm bazlı `HeldQuantity` ve `SoldQuantity` değerleri üzerinden uygulanır.

## Üç Haftalık Plan
- **1. hafta:** Proje/DB kurulumu, authentication, salon ve etkinlik backend'i.
- **2. hafta:** Rezervasyon, concurrency, kapasite kontrolü, mock ödeme, sipariş ve bilet.
- **3. hafta:** Angular arayüzü, API entegrasyonu, testler, hata düzeltmeleri ve dokümantasyon.

Gerçek ödeme, SMS/e-posta, mobil uygulama ve gelişmiş raporlama ilk sürüm kapsamı dışındadır.

## Son Sürüm Notları

- Admin paneli salon, bölüm, koltuk ve etkinlik oluşturma işlemlerini destekler.
- Admin etkinlik adı, açıklaması, tarihi ve yayın durumunu düzenleyebilir.
- Student rolü admin tarafından atanabilir; öğrenci indirimi rezervasyon sırasında otomatik uygulanır.
- Angular arayüzü kullanıcı satın alma akışını ve admin yönetim ekranını içerir.
