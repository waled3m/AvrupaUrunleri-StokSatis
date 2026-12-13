-- =====================================================================
-- Avrupa Ürünleri Stok ve Satış Yönetim Sistemi
-- 06 - İşlem verileri: alışlar, satışlar, ödemeler, fiyat değişiklikleri, iadeler
-- (Bu dosya 04 ve 05'ten SONRA çalıştırılır; tetikleyiciler sayesinde
--  stoklar, satış toplamları, garantiler ve fiyat geçmişi otomatik oluşur.)
-- =====================================================================


-- ---------------------------------------------------------------------
-- Alış faturaları (her alış kalemi eklendiğinde stok tetikleyici ile artar)
-- ---------------------------------------------------------------------

INSERT INTO "AlisFaturasi" ("tedarikciNo", "paraBirimiNo", "faturaTarihi", "nakliyeUcreti", "gumrukUcreti")
VALUES (1, 2, '2026-11-05', 120.00, 180.00),   -- 1: Elektro Großhandel (Almanya) - EUR
       (2, 2, '2026-11-08',  80.00, 100.00),   -- 2: Milano Casa (İtalya) - EUR
       (4, 1, '2026-11-12', 150.00,  90.00),   -- 3: Gulf Electronics (BAE) - USD
       (5, 1, '2026-11-15',   0.00,   0.00),   -- 4: Kawa Elektronik (Erbil) - USD
       (6, 3, '2026-11-20',   0.00,   0.00);   -- 5: Nıştiman Ticaret (Erbil) - IQD

INSERT INTO "AlisDetay" ("alisNo", "urunNo", "miktar", "birimFiyat")
VALUES -- Fatura 1 (EUR)
       (1, 7,  5, 120.00),     -- De'Longhi Mini Fırın
       (1, 8,  10, 40.00),     -- Bosch El Blenderi
       (1, 12, 6,  65.00),     -- Braun El Blenderi
       (1, 14, 10, 25.00),     -- Bosch Su Isıtıcısı
       (1, 15, 8,  75.00),     -- Logitech MX Keys S
       (1, 17, 15, 14.00),     -- Cherry KC 1000
       -- Fatura 2 (EUR)
       (2, 9,  8,  52.00),     -- Philips Ütü
       (2, 10, 10, 33.00),     -- Tefal Ütü
       (2, 11, 6,  58.00),     -- Philips Blender
       (2, 13, 6,  44.00),     -- Rowenta Ütü
       -- Fatura 3 (USD)
       (3, 1,  10, 185.00),    -- AirPods Pro 2
       (3, 2,  10, 100.00),    -- AirPods 4
       (3, 3,  5,  260.00),    -- Sony WH-1000XM5
       (3, 5,  4,  205.00),    -- Bose QC Ultra
       -- Fatura 4 (USD)
       (4, 4,  8,  85.00),     -- JBL Flip 6
       (4, 6,  15, 32.00),     -- JBL Tune 520BT
       (4, 16, 6,  72.00),     -- Logitech MX Master 3S
       (4, 18, 10, 26.00),     -- Logitech K380
       (4, 19, 12, 22.00),     -- Logitech MK270
       -- Fatura 5 (IQD)
       (5, 20, 10, 39000.00),  -- Anker Powerbank
       (5, 21, 20, 14500.00),  -- Samsung Şarj Adaptörü
       (5, 22, 30, 10500.00);  -- Apple USB-C Kablo


-- ---------------------------------------------------------------------
-- Satışlar
-- Satış kalemlerinde birimFiyat verilmez: tetikleyici ürünün güncel
-- fiyatını yazar, stoğu düşer, satış toplamını günceller ve garanti
-- kaydını oluşturur.
-- ---------------------------------------------------------------------

INSERT INTO "Satis" ("musteriNo", "satisTarihi")
VALUES (1,    '2026-11-20 10:30'),   -- 1
       (2,    '2026-11-22 14:15'),   -- 2
       (NULL, '2026-11-23 11:00'),   -- 3 (kayıtsız müşteri, peşin)
       (3,    '2026-11-25 16:40'),   -- 4
       (4,    '2026-11-28 12:20'),   -- 5
       (5,    '2026-12-01 18:05'),   -- 6
       (1,    '2026-12-02 13:30'),   -- 7
       (NULL, '2026-12-02 17:45');   -- 8 (kayıtsız müşteri, peşin)

INSERT INTO "SatisDetay" ("satisNo", "urunNo", "miktar")
VALUES (1, 1,  1),   -- satisDetayNo 1: AirPods Pro 2
       (1, 15, 1),   -- 2: Logitech MX Keys S
       (2, 7,  1),   -- 3: De'Longhi Mini Fırın
       (3, 22, 2),   -- 4: Apple USB-C Kablo (garantisiz)
       (3, 21, 1),   -- 5: Samsung Şarj Adaptörü
       (4, 3,  1),   -- 6: Sony WH-1000XM5
       (5, 9,  1),   -- 7: Philips Ütü
       (5, 8,  1),   -- 8: Bosch El Blenderi
       (6, 2,  2),   -- 9: AirPods 4
       (7, 16, 1),   -- 10: Logitech MX Master 3S
       (8, 6,  1);   -- 11: JBL Tune 520BT


-- ---------------------------------------------------------------------
-- Ödemeler (eksik ödenen satışlar müşterinin borcu olarak kalır)
-- ---------------------------------------------------------------------

INSERT INTO "Odeme" ("satisNo", "odemeTarihi", "tutar", "odemeTuru")
VALUES (1, '2026-11-20 10:30', 368.00, 'Nakit'),   -- tamamı ödendi
       (2, '2026-11-22 14:15', 100.00, 'Kart'),    -- 89 $ borç kaldı
       (3, '2026-11-23 11:00',  49.00, 'Nakit'),   -- tamamı ödendi
       (4, '2026-11-25 16:40', 200.00, 'Nakit'),   -- iki taksitte ödendi
       (4, '2026-12-01 10:00', 149.00, 'Nakit'),
       (5, '2026-11-28 12:20',  58.00, 'Havale'),  -- 100 $ borç kaldı
       (6, '2026-12-01 18:05', 278.00, 'Kart'),    -- tamamı ödendi
       (8, '2026-12-02 17:45',  49.00, 'Nakit');   -- tamamı ödendi
       -- 7 numaralı satışın hiç ödemesi yok (veresiye: 99 $)


-- ---------------------------------------------------------------------
-- İade (tetikleyici miktarı kontrol eder ve ürünü stoğa geri ekler)
-- ---------------------------------------------------------------------

INSERT INTO "Iade" ("satisDetayNo", "iadeTarihi", "miktar", "sebep")
VALUES (8, '2026-12-01', 1, 'Arızalı ürün - motor çalışmıyor');   -- 5 numaralı satıştaki Bosch blender


-- ---------------------------------------------------------------------
-- Fiyat değişiklikleri (tetikleyici eski ve yeni fiyatı FiyatGecmisi'ne yazar)
-- Önceki satışlar eski fiyatla kayıtlı kalır.
-- ---------------------------------------------------------------------

UPDATE "Urun" SET "satisFiyati" = 259.00 WHERE "urunNo" = 1;    -- AirPods Pro 2: 249 -> 259
UPDATE "Urun" SET "satisFiyati" = 55.00  WHERE "urunNo" = 10;   -- Tefal Ütü: 59 -> 55
