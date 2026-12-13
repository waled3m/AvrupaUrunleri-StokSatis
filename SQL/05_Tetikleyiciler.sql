-- =====================================================================
-- Avrupa Ürünleri Stok ve Satış Yönetim Sistemi
-- 05 - Tetikleyiciler (Trigger)
-- (Bu dosya "AvrupaUrunleri" veritabanına bağlıyken çalıştırılır.)
-- =====================================================================


-- ---------------------------------------------------------------------
-- 1) Satış kalemi eklenmeden önce: stok kontrolü ve stoktan düşme
--    - Ürün stokta yeterli değilse satış engellenir (RAISE EXCEPTION).
--    - Birim fiyat verilmemişse ürünün güncel satış fiyatı yazılır.
--    - Satılan miktar ürünün stoğundan düşülür.
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "satisStokKontrolTR1"()
RETURNS TRIGGER
AS
$$
DECLARE
    mevcutStok INTEGER;
    guncelFiyat NUMERIC;
BEGIN
    SELECT "stokMiktari", "satisFiyati" INTO mevcutStok, guncelFiyat
    FROM "Urun"
    WHERE "urunNo" = NEW."urunNo";

    IF NOT FOUND THEN
        RAISE EXCEPTION '% numaralı ürün bulunamadı.', NEW."urunNo";
    END IF;

    IF mevcutStok < NEW."miktar" THEN
        RAISE EXCEPTION 'Yetersiz stok! Ürün no: %, mevcut stok: %, istenen: %',
                        NEW."urunNo", mevcutStok, NEW."miktar";
    END IF;

    IF NEW."birimFiyat" IS NULL THEN
        NEW."birimFiyat" := guncelFiyat;
    END IF;

    UPDATE "Urun"
    SET "stokMiktari" = "stokMiktari" - NEW."miktar"
    WHERE "urunNo" = NEW."urunNo";

    RETURN NEW;
END;
$$
LANGUAGE "plpgsql";

CREATE TRIGGER "satisKalemiEklenmedenOnce"
BEFORE INSERT ON "SatisDetay"
FOR EACH ROW
EXECUTE PROCEDURE "satisStokKontrolTR1"();


-- ---------------------------------------------------------------------
-- 2) Alış kalemi eklendiğinde: stoğu artırma
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "alisStokArtirTR1"()
RETURNS TRIGGER
AS
$$
BEGIN
    UPDATE "Urun"
    SET "stokMiktari" = "stokMiktari" + NEW."miktar"
    WHERE "urunNo" = NEW."urunNo";

    RETURN NEW;
END;
$$
LANGUAGE "plpgsql";

CREATE TRIGGER "alisKalemiEklendiginde"
AFTER INSERT ON "AlisDetay"
FOR EACH ROW
EXECUTE PROCEDURE "alisStokArtirTR1"();


-- ---------------------------------------------------------------------
-- 3) Ürünün satış fiyatı değiştiğinde: fiyat geçmişine kayıt
--    (Ürünlerin birim fiyat değişimlerini izlemek için)
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "fiyatDegisikligiTR1"()
RETURNS TRIGGER
AS
$$
BEGIN
    IF NEW."satisFiyati" <> OLD."satisFiyati" THEN
        INSERT INTO "FiyatGecmisi" ("urunNo", "eskiFiyat", "yeniFiyat", "degisiklikTarihi")
        VALUES (OLD."urunNo", OLD."satisFiyati", NEW."satisFiyati", CURRENT_TIMESTAMP::TIMESTAMP);
    END IF;

    RETURN NEW;
END;
$$
LANGUAGE "plpgsql";

CREATE TRIGGER "urunFiyatiDegistiginde"
AFTER UPDATE OF "satisFiyati" ON "Urun"
FOR EACH ROW
EXECUTE PROCEDURE "fiyatDegisikligiTR1"();


-- ---------------------------------------------------------------------
-- 4) Satış kalemi eklendiğinde: otomatik garanti kaydı
--    Ürünün garanti süresi 0'dan büyükse; başlangıç = satış tarihi,
--    bitiş = satış tarihi + garanti süresi (ay).
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "garantiOlusturTR1"()
RETURNS TRIGGER
AS
$$
DECLARE
    garantiAy SMALLINT;
    satisGunu DATE;
BEGIN
    SELECT "garantiSuresiAy" INTO garantiAy FROM "Urun" WHERE "urunNo" = NEW."urunNo";

    IF garantiAy > 0 THEN
        SELECT "satisTarihi"::DATE INTO satisGunu FROM "Satis" WHERE "satisNo" = NEW."satisNo";

        INSERT INTO "Garanti" ("satisDetayNo", "baslangicTarihi", "bitisTarihi")
        VALUES (NEW."satisDetayNo", satisGunu, (satisGunu + MAKE_INTERVAL(months => garantiAy))::DATE);
    END IF;

    RETURN NEW;
END;
$$
LANGUAGE "plpgsql";

CREATE TRIGGER "satisKalemiEklendigindeGaranti"
AFTER INSERT ON "SatisDetay"
FOR EACH ROW
EXECUTE PROCEDURE "garantiOlusturTR1"();


-- ---------------------------------------------------------------------
-- 5) Satış kalemi eklendiğinde: satışın toplam tutarını güncelleme
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "satisToplamTR1"()
RETURNS TRIGGER
AS
$$
BEGIN
    UPDATE "Satis"
    SET "toplamTutar" = "toplamTutar" + NEW."miktar" * NEW."birimFiyat"
    WHERE "satisNo" = NEW."satisNo";

    RETURN NEW;
END;
$$
LANGUAGE "plpgsql";

CREATE TRIGGER "satisKalemiEklendigindeToplam"
AFTER INSERT ON "SatisDetay"
FOR EACH ROW
EXECUTE PROCEDURE "satisToplamTR1"();


-- ---------------------------------------------------------------------
-- 6) İade eklenmeden önce: miktar kontrolü ve stoğa geri ekleme
--    İade edilen toplam miktar, satılan miktarı geçemez.
--    İade edilen ürün stoğa geri eklenir.
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "iadeKontrolTR1"()
RETURNS TRIGGER
AS
$$
DECLARE
    satilanMiktar INTEGER;
    oncekiIadeler INTEGER;
    iadeUrunNo INTEGER;
BEGIN
    SELECT "miktar", "urunNo" INTO satilanMiktar, iadeUrunNo
    FROM "SatisDetay"
    WHERE "satisDetayNo" = NEW."satisDetayNo";

    IF NOT FOUND THEN
        RAISE EXCEPTION '% numaralı satış kalemi bulunamadı.', NEW."satisDetayNo";
    END IF;

    SELECT COALESCE(SUM("miktar"), 0) INTO oncekiIadeler
    FROM "Iade"
    WHERE "satisDetayNo" = NEW."satisDetayNo";

    IF oncekiIadeler + NEW."miktar" > satilanMiktar THEN
        RAISE EXCEPTION 'İade miktarı satılan miktarı geçemez! Satılan: %, önceki iadeler: %, istenen: %',
                        satilanMiktar, oncekiIadeler, NEW."miktar";
    END IF;

    UPDATE "Urun"
    SET "stokMiktari" = "stokMiktari" + NEW."miktar"
    WHERE "urunNo" = iadeUrunNo;

    RETURN NEW;
END;
$$
LANGUAGE "plpgsql";

CREATE TRIGGER "iadeEklenmedenOnce"
BEFORE INSERT ON "Iade"
FOR EACH ROW
EXECUTE PROCEDURE "iadeKontrolTR1"();
