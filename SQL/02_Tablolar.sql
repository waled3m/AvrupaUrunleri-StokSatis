-- =====================================================================
-- Avrupa Ürünleri Stok ve Satış Yönetim Sistemi
-- 02 - Tabloların, kısıtların ve indekslerin oluşturulması
-- (Bu dosya "AvrupaUrunleri" veritabanına bağlıyken çalıştırılır.)
-- =====================================================================


-- ---------------------------------------------------------------------
-- Ürün, Kategori, Marka
-- ---------------------------------------------------------------------

CREATE TABLE "Kategori" (
    "kategoriNo" SERIAL,
    "adi" VARCHAR(50) NOT NULL,
    "aciklama" VARCHAR(200),
    CONSTRAINT "kategoriPK" PRIMARY KEY ("kategoriNo"),
    CONSTRAINT "kategoriAdiUnique" UNIQUE ("adi")
);

CREATE TABLE "Marka" (
    "markaNo" SERIAL,
    "adi" VARCHAR(50) NOT NULL,
    "ulke" VARCHAR(40),
    CONSTRAINT "markaPK" PRIMARY KEY ("markaNo"),
    CONSTRAINT "markaAdiUnique" UNIQUE ("adi")
);

-- Kalıtım: üst tip (supertype)
-- urunTipi: 'S' Ses cihazı, 'E' Küçük ev aleti, 'B' Bilgisayar aksesuarı, 'D' Diğer (alt tipi yok -> kısmi bütünlük)
CREATE TABLE "Urun" (
    "urunNo" SERIAL,
    "barkod" CHAR(13) NOT NULL,
    "adi" VARCHAR(100) NOT NULL,
    "kategoriNo" INTEGER NOT NULL,
    "markaNo" INTEGER NOT NULL,
    "satisFiyati" NUMERIC(10,2) NOT NULL,
    "stokMiktari" INTEGER NOT NULL DEFAULT 0,
    "garantiSuresiAy" SMALLINT NOT NULL DEFAULT 0,
    "urunTipi" CHAR(1) NOT NULL,
    CONSTRAINT "urunPK" PRIMARY KEY ("urunNo"),
    CONSTRAINT "urunBarkodUnique" UNIQUE ("barkod"),
    CONSTRAINT "urunFiyatCheck" CHECK ("satisFiyati" > 0),
    CONSTRAINT "urunStokCheck" CHECK ("stokMiktari" >= 0),
    CONSTRAINT "urunGarantiCheck" CHECK ("garantiSuresiAy" >= 0),
    CONSTRAINT "urunTipiCheck" CHECK ("urunTipi" IN ('S', 'E', 'B', 'D'))
);

-- Kalıtım: alt tipler (subtype)
CREATE TABLE "SesCihazi" (
    "urunNo" INTEGER,
    "bluetoothSurumu" VARCHAR(10),
    "pilOmruSaat" SMALLINT,
    "gurultuEngelleme" BOOLEAN NOT NULL DEFAULT FALSE,
    CONSTRAINT "sesCihaziPK" PRIMARY KEY ("urunNo"),
    CONSTRAINT "sesCihaziPilCheck" CHECK ("pilOmruSaat" > 0)
);

CREATE TABLE "KucukEvAleti" (
    "urunNo" INTEGER,
    "gucWatt" SMALLINT NOT NULL,
    "voltaj" VARCHAR(20) NOT NULL DEFAULT '220-240V',
    "fisTipi" VARCHAR(30) NOT NULL,
    CONSTRAINT "kucukEvAletiPK" PRIMARY KEY ("urunNo"),
    CONSTRAINT "kucukEvAletiGucCheck" CHECK ("gucWatt" > 0)
);

CREATE TABLE "BilgisayarAksesuari" (
    "urunNo" INTEGER,
    "baglantiTipi" VARCHAR(20) NOT NULL,
    "klavyeDuzeni" VARCHAR(30),
    CONSTRAINT "bilgisayarAksesuariPK" PRIMARY KEY ("urunNo"),
    CONSTRAINT "bilgisayarAksesuariBaglantiCheck" CHECK ("baglantiTipi" IN ('Kablolu', 'Bluetooth', '2.4 GHz'))
);

CREATE TABLE "FiyatGecmisi" (
    "kayitNo" SERIAL,
    "urunNo" INTEGER NOT NULL,
    "eskiFiyat" NUMERIC(10,2) NOT NULL,
    "yeniFiyat" NUMERIC(10,2) NOT NULL,
    "degisiklikTarihi" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT "fiyatGecmisiPK" PRIMARY KEY ("kayitNo")
);


-- ---------------------------------------------------------------------
-- Para Birimi, Döviz Kuru
-- ---------------------------------------------------------------------

CREATE TABLE "ParaBirimi" (
    "paraBirimiNo" SERIAL,
    "kodu" CHAR(3) NOT NULL,
    "adi" VARCHAR(40) NOT NULL,
    "sembol" VARCHAR(5),
    CONSTRAINT "paraBirimiPK" PRIMARY KEY ("paraBirimiNo"),
    CONSTRAINT "paraBirimiKoduUnique" UNIQUE ("kodu")
);

-- usdKuru: 1 birim paranın ABD Doları karşılığı (örn. 1 EUR = 1.085000 USD)
CREATE TABLE "DovizKuru" (
    "kurNo" SERIAL,
    "paraBirimiNo" INTEGER NOT NULL,
    "tarih" DATE NOT NULL DEFAULT CURRENT_DATE,
    "usdKuru" NUMERIC(12,6) NOT NULL,
    CONSTRAINT "dovizKuruPK" PRIMARY KEY ("kurNo"),
    CONSTRAINT "dovizKuruUnique" UNIQUE ("paraBirimiNo", "tarih"),
    CONSTRAINT "dovizKuruCheck" CHECK ("usdKuru" > 0)
);


-- ---------------------------------------------------------------------
-- Tedarikçi (Kalıtım)
-- ---------------------------------------------------------------------

-- tedarikciTipi: 'D' Yurt dışı tedarikçi, 'Y' Yerel tüccar (toplam bütünlük)
CREATE TABLE "Tedarikci" (
    "tedarikciNo" SERIAL,
    "adi" VARCHAR(100) NOT NULL,
    "telefon" VARCHAR(20),
    "adres" VARCHAR(200),
    "tedarikciTipi" CHAR(1) NOT NULL,
    CONSTRAINT "tedarikciPK" PRIMARY KEY ("tedarikciNo"),
    CONSTRAINT "tedarikciTipiCheck" CHECK ("tedarikciTipi" IN ('D', 'Y'))
);

CREATE TABLE "YurtdisiTedarikci" (
    "tedarikciNo" INTEGER,
    "ulke" VARCHAR(40) NOT NULL,
    "paraBirimiNo" INTEGER NOT NULL,
    "webSitesi" VARCHAR(100),
    CONSTRAINT "yurtdisiTedarikciPK" PRIMARY KEY ("tedarikciNo")
);

CREATE TABLE "YerelTuccar" (
    "tedarikciNo" INTEGER,
    "sehir" VARCHAR(40) NOT NULL DEFAULT 'Erbil',
    "carsiAdi" VARCHAR(60),
    "odemeVadesiGun" SMALLINT NOT NULL DEFAULT 0,
    CONSTRAINT "yerelTuccarPK" PRIMARY KEY ("tedarikciNo"),
    CONSTRAINT "yerelTuccarVadeCheck" CHECK ("odemeVadesiGun" >= 0)
);


-- ---------------------------------------------------------------------
-- Alış (Tedarik)
-- ---------------------------------------------------------------------

CREATE TABLE "AlisFaturasi" (
    "alisNo" SERIAL,
    "tedarikciNo" INTEGER NOT NULL,
    "paraBirimiNo" INTEGER NOT NULL,
    "faturaTarihi" DATE NOT NULL DEFAULT CURRENT_DATE,
    "nakliyeUcreti" NUMERIC(10,2) NOT NULL DEFAULT 0,
    "gumrukUcreti" NUMERIC(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT "alisFaturasiPK" PRIMARY KEY ("alisNo"),
    CONSTRAINT "alisFaturasiUcretCheck" CHECK ("nakliyeUcreti" >= 0 AND "gumrukUcreti" >= 0)
);

CREATE TABLE "AlisDetay" (
    "alisDetayNo" SERIAL,
    "alisNo" INTEGER NOT NULL,
    "urunNo" INTEGER NOT NULL,
    "miktar" INTEGER NOT NULL,
    "birimFiyat" NUMERIC(10,2) NOT NULL,
    CONSTRAINT "alisDetayPK" PRIMARY KEY ("alisDetayNo"),
    CONSTRAINT "alisDetayMiktarCheck" CHECK ("miktar" > 0),
    CONSTRAINT "alisDetayFiyatCheck" CHECK ("birimFiyat" > 0)
);


-- ---------------------------------------------------------------------
-- Müşteri, Satış, Ödeme
-- ---------------------------------------------------------------------

CREATE TABLE "Musteri" (
    "musteriNo" SERIAL,
    "adi" VARCHAR(40) NOT NULL,
    "soyadi" VARCHAR(40) NOT NULL,
    "telefon" VARCHAR(20) NOT NULL,
    "sehir" VARCHAR(40),
    CONSTRAINT "musteriPK" PRIMARY KEY ("musteriNo"),
    CONSTRAINT "musteriTelefonUnique" UNIQUE ("telefon")
);

-- musteriNo boş olabilir: peşin satışlarda müşteri bilgisi girilmeyebilir
CREATE TABLE "Satis" (
    "satisNo" SERIAL,
    "musteriNo" INTEGER,
    "satisTarihi" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "toplamTutar" NUMERIC(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT "satisPK" PRIMARY KEY ("satisNo"),
    CONSTRAINT "satisTutarCheck" CHECK ("toplamTutar" >= 0)
);

CREATE TABLE "SatisDetay" (
    "satisDetayNo" SERIAL,
    "satisNo" INTEGER NOT NULL,
    "urunNo" INTEGER NOT NULL,
    "miktar" INTEGER NOT NULL,
    "birimFiyat" NUMERIC(10,2) NOT NULL,
    CONSTRAINT "satisDetayPK" PRIMARY KEY ("satisDetayNo"),
    CONSTRAINT "satisDetayMiktarCheck" CHECK ("miktar" > 0),
    CONSTRAINT "satisDetayFiyatCheck" CHECK ("birimFiyat" >= 0)
);

CREATE TABLE "Odeme" (
    "odemeNo" SERIAL,
    "satisNo" INTEGER NOT NULL,
    "odemeTarihi" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "tutar" NUMERIC(10,2) NOT NULL,
    "odemeTuru" VARCHAR(10) NOT NULL,
    CONSTRAINT "odemePK" PRIMARY KEY ("odemeNo"),
    CONSTRAINT "odemeTutarCheck" CHECK ("tutar" > 0),
    CONSTRAINT "odemeTuruCheck" CHECK ("odemeTuru" IN ('Nakit', 'Kart', 'Havale'))
);


-- ---------------------------------------------------------------------
-- Garanti, İade
-- ---------------------------------------------------------------------

CREATE TABLE "Garanti" (
    "garantiNo" SERIAL,
    "satisDetayNo" INTEGER NOT NULL,
    "baslangicTarihi" DATE NOT NULL,
    "bitisTarihi" DATE NOT NULL,
    "durum" VARCHAR(20) NOT NULL DEFAULT 'Aktif',
    CONSTRAINT "garantiPK" PRIMARY KEY ("garantiNo"),
    CONSTRAINT "garantiSatisDetayUnique" UNIQUE ("satisDetayNo"), -- bir satış kaleminin en fazla bir garantisi olur
    CONSTRAINT "garantiTarihCheck" CHECK ("bitisTarihi" >= "baslangicTarihi"),
    CONSTRAINT "garantiDurumCheck" CHECK ("durum" IN ('Aktif', 'Kullanıldı', 'Süresi Doldu'))
);

CREATE TABLE "Iade" (
    "iadeNo" SERIAL,
    "satisDetayNo" INTEGER NOT NULL,
    "iadeTarihi" DATE NOT NULL DEFAULT CURRENT_DATE,
    "miktar" INTEGER NOT NULL,
    "sebep" VARCHAR(200),
    CONSTRAINT "iadePK" PRIMARY KEY ("iadeNo"),
    CONSTRAINT "iadeMiktarCheck" CHECK ("miktar" > 0)
);


-- =====================================================================
-- Kalıtım: alt tip ile üst tip arasındaki bağıntılar
-- "CASCADE" kullanımının en uygun olduğu yer
-- =====================================================================

ALTER TABLE "SesCihazi"
    ADD CONSTRAINT "SesCihaziUrun" FOREIGN KEY ("urunNo")
    REFERENCES "Urun" ("urunNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "KucukEvAleti"
    ADD CONSTRAINT "KucukEvAletiUrun" FOREIGN KEY ("urunNo")
    REFERENCES "Urun" ("urunNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "BilgisayarAksesuari"
    ADD CONSTRAINT "BilgisayarAksesuariUrun" FOREIGN KEY ("urunNo")
    REFERENCES "Urun" ("urunNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "YurtdisiTedarikci"
    ADD CONSTRAINT "YurtdisiTedarikciTedarikci" FOREIGN KEY ("tedarikciNo")
    REFERENCES "Tedarikci" ("tedarikciNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "YerelTuccar"
    ADD CONSTRAINT "YerelTuccarTedarikci" FOREIGN KEY ("tedarikciNo")
    REFERENCES "Tedarikci" ("tedarikciNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;


-- =====================================================================
-- Diğer bağıntılar (yabancı anahtarlar)
-- Varsayılan davranış (NO ACTION): ilişkili kaydı olan bir kayıt silinemez.
-- Örn. satışı yapılmış bir ürün veya ürünü olan bir kategori silinemez.
-- =====================================================================

ALTER TABLE "Urun"
    ADD CONSTRAINT "UrunKategori" FOREIGN KEY ("kategoriNo")
    REFERENCES "Kategori" ("kategoriNo")
    ON UPDATE CASCADE;

ALTER TABLE "Urun"
    ADD CONSTRAINT "UrunMarka" FOREIGN KEY ("markaNo")
    REFERENCES "Marka" ("markaNo")
    ON UPDATE CASCADE;

-- Ürün silinirse fiyat geçmişi de silinir
ALTER TABLE "FiyatGecmisi"
    ADD CONSTRAINT "FiyatGecmisiUrun" FOREIGN KEY ("urunNo")
    REFERENCES "Urun" ("urunNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "DovizKuru"
    ADD CONSTRAINT "DovizKuruParaBirimi" FOREIGN KEY ("paraBirimiNo")
    REFERENCES "ParaBirimi" ("paraBirimiNo")
    ON UPDATE CASCADE;

ALTER TABLE "YurtdisiTedarikci"
    ADD CONSTRAINT "YurtdisiTedarikciParaBirimi" FOREIGN KEY ("paraBirimiNo")
    REFERENCES "ParaBirimi" ("paraBirimiNo")
    ON UPDATE CASCADE;

ALTER TABLE "AlisFaturasi"
    ADD CONSTRAINT "AlisFaturasiTedarikci" FOREIGN KEY ("tedarikciNo")
    REFERENCES "Tedarikci" ("tedarikciNo")
    ON UPDATE CASCADE;

ALTER TABLE "AlisFaturasi"
    ADD CONSTRAINT "AlisFaturasiParaBirimi" FOREIGN KEY ("paraBirimiNo")
    REFERENCES "ParaBirimi" ("paraBirimiNo")
    ON UPDATE CASCADE;

-- Fatura silinirse kalemleri de silinir
ALTER TABLE "AlisDetay"
    ADD CONSTRAINT "AlisDetayAlisFaturasi" FOREIGN KEY ("alisNo")
    REFERENCES "AlisFaturasi" ("alisNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "AlisDetay"
    ADD CONSTRAINT "AlisDetayUrun" FOREIGN KEY ("urunNo")
    REFERENCES "Urun" ("urunNo")
    ON UPDATE CASCADE;

ALTER TABLE "Satis"
    ADD CONSTRAINT "SatisMusteri" FOREIGN KEY ("musteriNo")
    REFERENCES "Musteri" ("musteriNo")
    ON UPDATE CASCADE;

-- Satış silinirse kalemleri ve ödemeleri de silinir
ALTER TABLE "SatisDetay"
    ADD CONSTRAINT "SatisDetaySatis" FOREIGN KEY ("satisNo")
    REFERENCES "Satis" ("satisNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "SatisDetay"
    ADD CONSTRAINT "SatisDetayUrun" FOREIGN KEY ("urunNo")
    REFERENCES "Urun" ("urunNo")
    ON UPDATE CASCADE;

ALTER TABLE "Odeme"
    ADD CONSTRAINT "OdemeSatis" FOREIGN KEY ("satisNo")
    REFERENCES "Satis" ("satisNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

-- Satış kalemi silinirse garanti ve iade kayıtları da silinir
ALTER TABLE "Garanti"
    ADD CONSTRAINT "GarantiSatisDetay" FOREIGN KEY ("satisDetayNo")
    REFERENCES "SatisDetay" ("satisDetayNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;

ALTER TABLE "Iade"
    ADD CONSTRAINT "IadeSatisDetay" FOREIGN KEY ("satisDetayNo")
    REFERENCES "SatisDetay" ("satisDetayNo")
    ON DELETE CASCADE
    ON UPDATE CASCADE;


-- =====================================================================
-- İndeksler (arama işlemlerini hızlandırmak için)
-- =====================================================================

CREATE INDEX "urunAdiIndex" ON "Urun" USING btree ("adi");
CREATE INDEX "musteriSoyadiIndex" ON "Musteri" USING btree ("soyadi");
