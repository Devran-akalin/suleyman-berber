# Süleyman Berber — online randevu

Kağıthane Hürriyet Mahallesi'ndeki berber işletmesi için ASP.NET Core MVC web uygulaması. Ziyaretçiler randevu talebi oluşturabilir; yönetim ekranı randevuları listeler, düzenler, onaylar ve siler. Saatler PostgreSQL'de saklanır ve aynı zaman aralığına ikinci randevu veritabanı kısıtıyla engellenir.

## Teknoloji

- ASP.NET Core MVC / .NET 10
- PostgreSQL ve Npgsql
- Razor Views, HTML, CSS ve JavaScript

## Yerelde çalıştırma

1. .NET 10 SDK ve PostgreSQL kur.
2. `DATABASE_URL` değişkenine PostgreSQL bağlantı metnini ekle. Npgsql biçimi: `Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require`.
3. `ADMIN_PASSWORD` değişkenine güçlü bir yönetim şifresi ekle.
4. Uygulama klasöründe `dotnet restore` ardından `dotnet run` çalıştır.
5. Yönetim paneli `/Yonetim/Giris` adresindedir.

PowerShell:

```powershell
$env:DATABASE_URL = 'Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require'
$env:ADMIN_PASSWORD = 'uzun-ve-tahmin-edilmesi-zor-bir-sifre'
dotnet run
```

İlk veritabanı bağlantısında `bookings` tablosu otomatik oluşturulur. Randevu saatleri 08.00–19.30 arası yarım saatlik aralıklarla alınır; işletme kapanış saati 20.00'dir.

## Yayına alma

.NET 10 destekleyen bir ASP.NET host ve yönetilen PostgreSQL servisi kullan. Host panelinde `DATABASE_URL` ve `ADMIN_PASSWORD` değerlerini secret/environment variable olarak tanımla; bunları GitHub'a ekleme. Canlı URL'yi ve yönetim şifresini yalnızca işletme sahibiyle paylaş. Yayından önce yönetim paneli ve randevu akışını kontrol et.

## Müşteri brief'i ve son kişiselleştirme

Mevcut brief bilgisi WhatsApp mesajından: müşteri "rezarvasyon sitesi istiyorum" dedi. Mesajın ekran görüntüsünü teslim kanıtı olarak kendin ekle. Brief kısa olduğu için müşteriden açık adres, telefon, randevu onay yöntemini de öğrenip siteyi güncelle.

- Konum şu anda mahalle seviyesinde; açık adres ve harita pini eklenmeli.
- Telefon numarası bilinmediği için telefonla bildirim gönderilmiyor. Yönetim paneli yeni talepleri gösteriyor.
- Fiyatlar doğrulanmadığı için sitede fiyat belirtilmiyor.

## Teslim kontrol listesi

- [ ] WhatsApp brief kanıtını ekle.
- [ ] Gerçek adres ve telefon bilgilerini müşteriyle doğrula.
- [ ] PostgreSQL ve yönetim şifresini hosting ortamında tanımla.
- [ ] Kaynak kodu GitHub'a gönder.
- [ ] Canlı siteyi ve yönetim panelini kontrol et.
- [ ] Canlı URL'yi teslim et ve müşteriden geri bildirim al.

## Ücretsiz ders yayını

Proje klasörünün içeriğini kendi GitHub depona ekle. render.yaml ve Dockerfile depo kökünde bulunmalı. Render panelinde New → Blueprint ile depoyu seç. İki kaynağın da Free olduğunu kontrol edip Deploy Blueprint ile başlat. Web servisi hazır olduğunda HTTPS adresini aç. Yönetim parolası web servisinin Environment bölümündeki ADMIN_PASSWORD değeridir. Ücretsiz veritabanı 30 gün sonra sona erer.
