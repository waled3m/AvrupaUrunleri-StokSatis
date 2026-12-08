-- =====================================================================
-- Avrupa Ürünleri Stok ve Satış Yönetim Sistemi
-- 01 - Veritabanının oluşturulması
-- (Bu dosya "postgres" veritabanına bağlıyken çalıştırılır.)
-- =====================================================================

CREATE DATABASE "AvrupaUrunleri"
ENCODING='UTF-8'
LC_COLLATE='tr-TR' -- Windows'ta 'tr_TR.UTF-8' yerine bu isim kullanılır (sıralama/karşılaştırma)
LC_CTYPE='tr-TR'   -- (büyük/küçük harf dönüşümü vb.)
OWNER postgres
TEMPLATE=template0;
