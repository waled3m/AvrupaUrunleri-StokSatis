-- =====================================================================
-- Avrupa Ürünleri Stok ve Satış Yönetim Sistemi
-- 03 - Temel (tanım) verilerinin eklenmesi
-- (Bu dosya "AvrupaUrunleri" veritabanına bağlıyken, 02'den sonra çalıştırılır.)
--
-- Not: Ürünlerin stok miktarı başlangıçta 0'dır. Stoklar, alış faturaları
-- eklendiğinde tetikleyici (trigger) ile otomatik olarak artacaktır.
-- Alış, satış, ödeme, garanti ve iade verileri fonksiyonlar ve
-- tetikleyiciler oluşturulduktan sonra eklenecektir.
-- =====================================================================


-- ---------------------------------------------------------------------
-- Para birimleri ve döviz kurları (1 birim = ? USD)
-- ---------------------------------------------------------------------

INSERT INTO "ParaBirimi" ("kodu", "adi", "sembol")
VALUES ('USD', 'ABD Doları', '$'),     -- 1
       ('EUR', 'Euro', '€'),           -- 2
       ('IQD', 'Irak Dinarı', 'IQD');  -- 3

INSERT INTO "DovizKuru" ("paraBirimiNo", "tarih", "usdKuru")
VALUES (1, '2026-11-01', 1.000000),
       (2, '2026-11-01', 1.078000),
       (3, '2026-11-01', 0.000763),
       (1, '2026-12-01', 1.000000),
       (2, '2026-12-01', 1.085000),
       (3, '2026-12-01', 0.000765);


-- ---------------------------------------------------------------------
-- Kategoriler ve markalar
-- ---------------------------------------------------------------------

INSERT INTO "Kategori" ("adi", "aciklama")
VALUES ('Kulaklık ve Hoparlör', 'Kablosuz kulaklıklar ve taşınabilir hoparlörler'),   -- 1
       ('Mutfak Aletleri', 'Fırın, blender, su ısıtıcısı vb.'),                        -- 2
       ('Ütü ve Bakım', 'Ütüler ve kişisel bakım ürünleri'),                           -- 3
       ('Bilgisayar Aksesuarları', 'Klavye, fare ve setler'),                          -- 4
       ('Telefon Aksesuarları', 'Şarj aleti, kablo, powerbank vb.');                   -- 5

INSERT INTO "Marka" ("adi", "ulke")
VALUES ('Apple', 'ABD'),             -- 1
       ('Sony', 'Japonya'),          -- 2
       ('JBL', 'ABD'),               -- 3
       ('Bose', 'ABD'),              -- 4
       ('Bosch', 'Almanya'),         -- 5
       ('Philips', 'Hollanda'),      -- 6
       ('Braun', 'Almanya'),         -- 7
       ('Tefal', 'Fransa'),          -- 8
       ('De''Longhi', 'İtalya'),     -- 9
       ('Rowenta', 'Almanya'),       -- 10
       ('Logitech', 'İsviçre'),      -- 11
       ('Cherry', 'Almanya'),        -- 12
       ('Anker', 'Çin'),             -- 13
       ('Samsung', 'Güney Kore');    -- 14


-- ---------------------------------------------------------------------
-- Ürünler (Kalıtım: önce üst tip "Urun", sonra alt tip tablosu)
-- ---------------------------------------------------------------------

INSERT INTO "Urun" ("barkod", "adi", "kategoriNo", "markaNo", "satisFiyati", "garantiSuresiAy", "urunTipi")
VALUES
    -- Ses cihazları ('S')
    ('0194253397212', 'Apple AirPods Pro 2',                 1, 1,  249.00, 12, 'S'),  -- 1
    ('0195949052576', 'Apple AirPods 4',                     1, 1,  139.00, 12, 'S'),  -- 2
    ('4548736132610', 'Sony WH-1000XM5 Kulaklık',            1, 2,  349.00, 24, 'S'),  -- 3
    ('6925281995590', 'JBL Flip 6 Bluetooth Hoparlör',       1, 3,  119.00, 12, 'S'),  -- 4
    ('0017817848865', 'Bose QuietComfort Ultra Earbuds',     1, 4,  279.00, 12, 'S'),  -- 5
    ('6925281964572', 'JBL Tune 520BT Kulaklık',             1, 3,   49.00, 12, 'S'),  -- 6
    -- Küçük ev aletleri ('E')
    ('8004399332096', 'De''Longhi Mini Fırın 24L',           2, 9,  189.00, 24, 'E'),  -- 7
    ('4242005275604', 'Bosch ErgoMixx El Blenderi',          2, 5,   69.00, 24, 'E'),  -- 8
    ('8710103904727', 'Philips Azur Buharlı Ütü',            3, 6,   89.00, 24, 'E'),  -- 9
    ('3121040079415', 'Tefal Express Steam Ütü',             3, 8,   59.00, 24, 'E'),  -- 10
    ('8720389001254', 'Philips 5000 Serisi Blender',         2, 6,   99.00, 24, 'E'),  -- 11
    ('8021098771542', 'Braun MultiQuick 7 El Blenderi',      2, 7,  109.00, 24, 'E'),  -- 12
    ('3221614004563', 'Rowenta Focus Buharlı Ütü',           3, 10,  75.00, 24, 'E'),  -- 13
    ('4242005186405', 'Bosch Su Isıtıcısı 1.7L',             2, 5,   45.00, 24, 'E'),  -- 14
    -- Bilgisayar aksesuarları ('B')
    ('5099206105205', 'Logitech MX Keys S Klavye',           4, 11, 119.00, 12, 'B'),  -- 15
    ('5099206104109', 'Logitech MX Master 3S Fare',          4, 11,  99.00, 12, 'B'),  -- 16
    ('4025112087830', 'Cherry KC 1000 Klavye',               4, 12,  25.00, 24, 'B'),  -- 17
    ('5099206066780', 'Logitech K380 Klavye',                4, 11,  39.00, 12, 'B'),  -- 18
    ('5099206039067', 'Logitech MK270 Klavye-Fare Seti',     4, 11,  35.00, 12, 'B'),  -- 19
    -- Diğer ürünler ('D') - alt tip tablosu yok (kısmi bütünlük)
    ('0194644098278', 'Anker PowerCore 20000 Powerbank',     5, 13,  45.00, 18, 'D'),  -- 20
    ('8806094937960', 'Samsung 25W Şarj Adaptörü',           5, 14,  19.00, 12, 'D'),  -- 21
    ('0194253433903', 'Apple USB-C Şarj Kablosu 1m',         5, 1,   15.00,  0, 'D');  -- 22 (garantisiz)

INSERT INTO "SesCihazi" ("urunNo", "bluetoothSurumu", "pilOmruSaat", "gurultuEngelleme")
VALUES (1, '5.3', 6,  TRUE),
       (2, '5.3', 5,  FALSE),
       (3, '5.2', 30, TRUE),
       (4, '5.1', 12, FALSE),
       (5, '5.3', 6,  TRUE),
       (6, '5.3', 57, FALSE);

INSERT INTO "KucukEvAleti" ("urunNo", "gucWatt", "voltaj", "fisTipi")
VALUES (7,  1400, '220-240V', 'Tip F (Schuko)'),
       (8,  1000, '220-240V', 'Tip F (Schuko)'),
       (9,  2600, '220-240V', 'Tip G (İngiliz)'),
       (10, 2400, '220-240V', 'Tip F (Schuko)'),
       (11, 1200, '220-240V', 'Tip G (İngiliz)'),
       (12, 1000, '220-240V', 'Tip F (Schuko)'),
       (13, 2700, '220-240V', 'Tip F (Schuko)'),
       (14, 2400, '220-240V', 'Tip G (İngiliz)');

INSERT INTO "BilgisayarAksesuari" ("urunNo", "baglantiTipi", "klavyeDuzeni")
VALUES (15, 'Bluetooth', 'QWERTZ (Almanca)'),
       (16, 'Bluetooth', NULL),                  -- fare: klavye düzeni yok
       (17, 'Kablolu',   'QWERTZ (Almanca)'),
       (18, 'Bluetooth', 'QWERTY (İngilizce)'),
       (19, '2.4 GHz',   'QWERTY (Arapça-İngilizce)');


-- ---------------------------------------------------------------------
-- Tedarikçiler (Kalıtım: önce üst tip "Tedarikci", sonra alt tip tablosu)
-- ---------------------------------------------------------------------

INSERT INTO "Tedarikci" ("adi", "telefon", "adres", "tedarikciTipi")
VALUES ('Elektro Großhandel GmbH',      '+49 69 5550 1001', 'Frankfurt, Almanya',       'D'),  -- 1
       ('Milano Casa Import S.r.l.',    '+39 02 5550 2002', 'Milano, İtalya',           'D'),  -- 2
       ('EuroTech Distribution B.V.',   '+31 20 5550 3003', 'Amsterdam, Hollanda',      'D'),  -- 3
       ('Gulf Electronics FZE',         '+971 4 555 4004',  'Dubai, BAE',               'D'),  -- 4
       ('Kawa Elektronik',              '+964 750 555 0105', 'Kayseri Çarşısı, Erbil',  'Y'),  -- 5
       ('Nıştiman Ticaret',             '+964 751 555 0206', 'Nıştiman Çarşısı, Erbil', 'Y'),  -- 6
       ('Zana Elektrik',                '+964 770 555 0307', 'Langa Çarşısı, Erbil',    'Y');  -- 7

INSERT INTO "YurtdisiTedarikci" ("tedarikciNo", "ulke", "paraBirimiNo", "webSitesi")
VALUES (1, 'Almanya',  2, 'www.elektro-grosshandel.example'),
       (2, 'İtalya',   2, 'www.milanocasa.example'),
       (3, 'Hollanda', 2, 'www.eurotech.example'),
       (4, 'BAE',      1, 'www.gulfelectronics.example');

INSERT INTO "YerelTuccar" ("tedarikciNo", "sehir", "carsiAdi", "odemeVadesiGun")
VALUES (5, 'Erbil', 'Kayseri Çarşısı',  30),
       (6, 'Erbil', 'Nıştiman Çarşısı', 15),
       (7, 'Erbil', 'Langa Çarşısı',     0);


-- ---------------------------------------------------------------------
-- Müşteriler
-- ---------------------------------------------------------------------

INSERT INTO "Musteri" ("adi", "soyadi", "telefon", "sehir")
VALUES ('Aram',    'Ahmed',   '+964 750 555 1001', 'Erbil'),        -- 1
       ('Şilan',   'Kerim',   '+964 750 555 1002', 'Erbil'),        -- 2
       ('Dilşad',  'Ömer',    '+964 751 555 1003', 'Duhok'),        -- 3
       ('Rebin',   'Hasan',   '+964 770 555 1004', 'Süleymaniye'),  -- 4
       ('Sara',    'Mahmud',  '+964 750 555 1005', 'Erbil'),        -- 5
       ('Havre',   'Ali',     '+964 751 555 1006', 'Erbil'),        -- 6
       ('Lana',    'Aziz',    '+964 770 555 1007', 'Kerkük'),       -- 7
       ('Karvan',  'Raşid',   '+964 750 555 1008', 'Erbil');        -- 8
