# Avrupa Ürünleri Stok ve Satış Yönetim Sistemi

BSM211 Veritabanı Yönetim Sistemleri dersi dönem projesi (Sakarya Üniversitesi, 2026).

Erbil'de Avrupa'dan getirilen elektronik ürünleri ve küçük ev aletlerini satan bir mağaza için
stok, alış, satış, ödeme, garanti ve iade yönetim sistemi. Proje **Database-First** yaklaşımı ile
hazırlanmıştır: önce veritabanı (ER diyagramı ve SQL betikleri) tasarlanmış, uygulama mevcut
veritabanını kullanacak şekilde yazılmıştır.

## Klasörler

| Klasör | İçerik |
|---|---|
| `Diyagram/` | Crow's Foot gösterimiyle ER diyagramı (`.drawio` ve `.png`) |
| `SQL/` | Veritabanını oluşturan betikler (sırayla çalıştırılır) |
| `App/AvrupaUrunleriApp/` | C# Windows Forms masaüstü uygulaması |

## Veritabanı (PostgreSQL)

- **20 tablo**, iki kalıtım (genelleme/özelleştirme) ilişkisi:
  - `Urun` → `SesCihazi`, `KucukEvAleti`, `BilgisayarAksesuari` (ayrık, kısmi)
  - `Tedarikci` → `YurtdisiTedarikci`, `YerelTuccar` (ayrık, tam)
- **Fonksiyonlar ve saklı yordam** (`SQL/04_Fonksiyonlar.sql`):
  - `urunEkle`: ürünü üst tip ve alt tip tablosuna birlikte ekler
  - `urunAra`: ürün arama (tablo döndüren fonksiyon)
  - `satisYap`: satış, satış kalemi ve ödemeyi tek işlemde kaydeden saklı yordam (`CALL`)
  - `musteriBorcu`: müşterinin borcunu hesaplar (satışlar − ödemeler − iadeler)
  - `urunKari`: döviz kuru, nakliye ve gümrük payı dahil ortalama maliyet ve kâr
- **Tetikleyiciler** (`SQL/05_Tetikleyiciler.sql`):
  - Satışta stok kontrolü, birim fiyatın atanması ve stoğun düşürülmesi
  - Alışta stoğun artırılması
  - Satış fiyatı değişince eski ve yeni fiyatın `FiyatGecmisi` tablosuna yazılması
  - Garanti süresi olan ürün satılınca garanti kaydının oluşturulması
  - Satışın toplam tutarının hesaplanması
  - İadede miktar kontrolü ve stoğun geri artırılması

### Kurulum

Betikler aşağıdaki sırayla çalıştırılır:

1. `01_VeritabaniOlustur.sql`: `postgres` veritabanına bağlıyken çalıştırılır
   (`LC_COLLATE='tr-TR'` Windows'a göre yazılmıştır).
2. `02_Tablolar.sql` → `06_IslemVerileri.sql`: `AvrupaUrunleri` veritabanına bağlıyken çalıştırılır.

`06_IslemVerileri.sql` tetikleyicilerden geçmesi gereken alış, satış, ödeme ve iade kayıtlarını
içerdiği için tetikleyicilerden (`05`) sonra çalıştırılır.

## Uygulama (C#)

- .NET 10, Windows Forms, ADO.NET + [Npgsql](https://www.npgsql.org/) (Entity Framework kullanılmamıştır;
  SQL komutları doğrudan yazılmıştır).
- Sekmeler:

| Sekme | İşlemler | Kullanılan fonksiyon |
|---|---|---|
| Ürünler | Arama, Ekleme, Güncelleme, Silme | `urunAra`, `urunEkle` |
| Satış | Kayıtlı veya kayıtsız müşteriye satış, veresiye | `satisYap` |
| Müşteriler | Müşteri listesi, borçlar, müşterinin satışları | `musteriBorcu` |
| Kâr Raporu | Ürün bazında maliyet ve kâr | `urunKari` |

### Çalıştırma

```
dotnet run --project App/AvrupaUrunleriApp
```

Bağlantı bilgisi `App/AvrupaUrunleriApp/Veritabani.cs` dosyasındadır
(`Host=localhost;Port=5432;Database=AvrupaUrunleri;Username=postgres`).
Parola koda yazılmamıştır; Npgsql parolayı Windows'ta `%APPDATA%\postgresql\pgpass.conf`
dosyasından okur. Bu dosyaya şu biçimde bir satır eklenir:

```
localhost:5432:AvrupaUrunleri:postgres:PAROLA
```
