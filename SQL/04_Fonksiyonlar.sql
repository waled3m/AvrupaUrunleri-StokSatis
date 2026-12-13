-- =====================================================================
-- Avrupa Ürünleri Stok ve Satış Yönetim Sistemi
-- 04 - Fonksiyonlar ve saklı yordam (uygulama tarafından çağrılır)
-- (Bu dosya "AvrupaUrunleri" veritabanına bağlıyken çalıştırılır.)
-- =====================================================================


-- ---------------------------------------------------------------------
-- 1) urunEkle: Kalıtım kullanıldığında veri ekleme
--    Ürünü önce üst tip "Urun" tablosuna ekler, oluşan "urunNo" değerini
--    RETURNING ... INTO ile alır ve ürün tipine göre ilgili alt tip
--    tablosuna ekler. Yeni ürünün numarasını döndürür.
--    Uygulamada: Ürün Ekleme ekranı
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "urunEkle"(
    urunBarkod VARCHAR,
    urunAdi VARCHAR,
    kategori INTEGER,
    marka INTEGER,
    fiyat NUMERIC,
    garantiAy INTEGER,
    tip VARCHAR,                          -- 'S', 'E', 'B' veya 'D'
    bluetooth VARCHAR DEFAULT NULL,       -- SesCihazi
    pilSaat INTEGER DEFAULT NULL,         -- SesCihazi
    gurultuEng BOOLEAN DEFAULT FALSE,     -- SesCihazi
    watt INTEGER DEFAULT NULL,            -- KucukEvAleti
    volt VARCHAR DEFAULT '220-240V',      -- KucukEvAleti
    fis VARCHAR DEFAULT NULL,             -- KucukEvAleti
    baglanti VARCHAR DEFAULT NULL,        -- BilgisayarAksesuari
    klavye VARCHAR DEFAULT NULL           -- BilgisayarAksesuari
)
RETURNS INTEGER
AS
$$
DECLARE
    yeniUrunNo INTEGER;
BEGIN
    INSERT INTO "Urun" ("barkod", "adi", "kategoriNo", "markaNo", "satisFiyati", "garantiSuresiAy", "urunTipi")
    VALUES (urunBarkod, urunAdi, kategori, marka, fiyat, garantiAy, tip)
    RETURNING "urunNo" INTO yeniUrunNo;

    IF tip = 'S' THEN
        INSERT INTO "SesCihazi" ("urunNo", "bluetoothSurumu", "pilOmruSaat", "gurultuEngelleme")
        VALUES (yeniUrunNo, bluetooth, pilSaat, gurultuEng);
    ELSEIF tip = 'E' THEN
        INSERT INTO "KucukEvAleti" ("urunNo", "gucWatt", "voltaj", "fisTipi")
        VALUES (yeniUrunNo, watt, volt, fis);
    ELSEIF tip = 'B' THEN
        INSERT INTO "BilgisayarAksesuari" ("urunNo", "baglantiTipi", "klavyeDuzeni")
        VALUES (yeniUrunNo, baglanti, klavye);
    END IF;
    -- 'D' (Diğer) tipindeki ürünlerin alt tip kaydı yoktur (kısmi bütünlük)

    RETURN yeniUrunNo;
END;
$$
LANGUAGE "plpgsql";

-- Fonksiyon çağrısı (örnek):
-- SELECT "urunEkle"('8710103999999', 'Philips Saç Kurutma Makinesi', 3, 6, 39.00, 24, 'E',
--                   watt => 2100, fis => 'Tip F (Schuko)');


-- ---------------------------------------------------------------------
-- 2) urunAra: Tablo döndüren fonksiyon
--    Ürün adı, marka adı veya barkoda göre arama yapar. Kategori
--    verilmezse (NULL) tüm kategorilerde arar.
--    Uygulamada: Arama ekranı
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "urunAra"(aranan VARCHAR, kategori INTEGER DEFAULT NULL)
RETURNS TABLE("urunNo" INTEGER, "barkod" CHAR(13), "urunAdi" VARCHAR, "kategoriAdi" VARCHAR,
              "markaAdi" VARCHAR, "satisFiyati" NUMERIC, "stokMiktari" INTEGER, "urunTipi" CHAR(1))
AS
$$
BEGIN
    RETURN QUERY
    SELECT "Urun"."urunNo", "Urun"."barkod", "Urun"."adi", "Kategori"."adi", "Marka"."adi",
           "Urun"."satisFiyati", "Urun"."stokMiktari", "Urun"."urunTipi"
    FROM "Urun"
    INNER JOIN "Kategori" ON "Urun"."kategoriNo" = "Kategori"."kategoriNo"
    INNER JOIN "Marka" ON "Urun"."markaNo" = "Marka"."markaNo"
    WHERE ("Urun"."adi" ILIKE '%' || aranan || '%'
           OR "Marka"."adi" ILIKE '%' || aranan || '%'
           OR "Urun"."barkod" = aranan)
      AND (kategori IS NULL OR "Urun"."kategoriNo" = kategori)
    ORDER BY "Urun"."adi";
END;
$$
LANGUAGE "plpgsql";

-- Fonksiyon çağrısı:
-- SELECT * FROM "urunAra"('airpods');
-- SELECT * FROM "urunAra"('', 2);   -- 2 numaralı kategorideki tüm ürünler


-- ---------------------------------------------------------------------
-- 3) satisYap: Saklı yordam (stored procedure) - CALL ile çağrılır
--    Tek ürünlük bir satış oluşturur: Satis + SatisDetay + (varsa) Odeme.
--    - Birim fiyat ve stok kontrolü SatisDetay tetikleyicisi ile yapılır.
--    - Ödenen tutar satış tutarından az ise kalan tutar müşterinin borcu olur
--      (veresiye); veresiye satış yalnızca kayıtlı müşteriye yapılabilir.
--    - Hata olursa yapılan tüm işlemler geri alınır.
--    Yeni satışın numarası INOUT parametresi ile döndürülür.
--    Uygulamada: Satış ekranı
-- ---------------------------------------------------------------------
CREATE OR REPLACE PROCEDURE "satisYap"(
    musteri INTEGER,           -- kayıtsız (peşin) satışta NULL
    urun INTEGER,
    adet INTEGER,
    odenen NUMERIC,
    odemeSekli VARCHAR,        -- 'Nakit', 'Kart', 'Havale'
    INOUT yeniSatisNo INTEGER DEFAULT NULL
)
LANGUAGE "plpgsql"
AS
$$
DECLARE
    satisTutari NUMERIC;
BEGIN
    IF adet IS NULL OR adet <= 0 THEN
        RAISE EXCEPTION 'Satış miktarı sıfırdan büyük olmalıdır.';
    END IF;
    IF odenen IS NULL OR odenen < 0 THEN
        RAISE EXCEPTION 'Ödenen tutar negatif olamaz.';
    END IF;

    INSERT INTO "Satis" ("musteriNo") VALUES (musteri)
    RETURNING "satisNo" INTO yeniSatisNo;

    -- birimFiyat verilmez; tetikleyici ürünün güncel satış fiyatını yazar
    INSERT INTO "SatisDetay" ("satisNo", "urunNo", "miktar")
    VALUES (yeniSatisNo, urun, adet);

    -- toplamTutar, SatisDetay tetikleyicisi tarafından hesaplandı
    SELECT "toplamTutar" INTO satisTutari FROM "Satis" WHERE "satisNo" = yeniSatisNo;

    IF odenen > satisTutari THEN
        RAISE EXCEPTION 'Ödenen tutar (%) satış tutarından (%) fazla olamaz.', odenen, satisTutari;
    END IF;
    IF odenen < satisTutari AND musteri IS NULL THEN
        RAISE EXCEPTION 'Veresiye (borçlu) satış yalnızca kayıtlı müşterilere yapılabilir.';
    END IF;

    IF odenen > 0 THEN
        INSERT INTO "Odeme" ("satisNo", "tutar", "odemeTuru")
        VALUES (yeniSatisNo, odenen, odemeSekli);
    END IF;
END;
$$;

-- Saklı yordam çağrısı:
-- CALL "satisYap"(1, 4, 1, 119, 'Nakit');


-- ---------------------------------------------------------------------
-- 4) musteriBorcu: Müşterinin toplam borcunu hesaplar
--    Borç = satışların toplamı - ödemelerin toplamı - iade edilen ürünlerin tutarı
--    Uygulamada: Müşteri ekranı
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "musteriBorcu"(musteri INTEGER)
RETURNS NUMERIC
AS
$$
DECLARE
    toplamSatis NUMERIC;
    toplamOdeme NUMERIC;
    toplamIade NUMERIC;
BEGIN
    toplamSatis := (SELECT COALESCE(SUM("toplamTutar"), 0)
                    FROM "Satis"
                    WHERE "musteriNo" = musteri);

    toplamOdeme := (SELECT COALESCE(SUM("Odeme"."tutar"), 0)
                    FROM "Odeme"
                    INNER JOIN "Satis" ON "Odeme"."satisNo" = "Satis"."satisNo"
                    WHERE "Satis"."musteriNo" = musteri);

    toplamIade := (SELECT COALESCE(SUM("Iade"."miktar" * "SatisDetay"."birimFiyat"), 0)
                   FROM "Iade"
                   INNER JOIN "SatisDetay" ON "Iade"."satisDetayNo" = "SatisDetay"."satisDetayNo"
                   INNER JOIN "Satis" ON "SatisDetay"."satisNo" = "Satis"."satisNo"
                   WHERE "Satis"."musteriNo" = musteri);

    RETURN ROUND(toplamSatis - toplamOdeme - toplamIade, 2);
END;
$$
LANGUAGE "plpgsql";

-- Fonksiyon çağrısı:
-- SELECT "musteriBorcu"(4);


-- ---------------------------------------------------------------------
-- 5) urunKari: Bir ürünün ortalama maliyetini ve birim kârını (USD) hesaplar
--    Her alış kalemi için:
--      maliyet = (birim alış fiyatı x miktar + faturanın nakliye ve gümrük
--                 masraflarından bu kaleme düşen pay) x döviz kuru
--    Döviz kuru: faturanın para biriminin, fatura tarihindeki (veya bu
--    tarihten önceki en yakın) ABD Doları karşılığı.
--    Masraf payı: masraflar faturadaki ürün adetlerine göre paylaştırılır.
--    Uygulamada: Ürün detay ekranı
-- ---------------------------------------------------------------------
CREATE OR REPLACE FUNCTION "urunKari"(urun INTEGER)
RETURNS TABLE("satisFiyatiUsd" NUMERIC, "maliyetUsd" NUMERIC, "birimKarUsd" NUMERIC, "karYuzdesi" NUMERIC)
AS
$$
DECLARE
    kalem RECORD;
    kur NUMERIC;
    faturadakiAdet INTEGER;
    toplamMaliyet NUMERIC := 0;
    toplamAdet INTEGER := 0;
BEGIN
    SELECT "Urun"."satisFiyati" INTO "satisFiyatiUsd" FROM "Urun" WHERE "Urun"."urunNo" = urun;
    IF NOT FOUND THEN
        RAISE EXCEPTION '% numaralı ürün bulunamadı.', urun;
    END IF;

    FOR kalem IN
        SELECT "AlisDetay"."miktar", "AlisDetay"."birimFiyat", "AlisFaturasi"."alisNo",
               "AlisFaturasi"."paraBirimiNo", "AlisFaturasi"."faturaTarihi",
               "AlisFaturasi"."nakliyeUcreti", "AlisFaturasi"."gumrukUcreti"
        FROM "AlisDetay"
        INNER JOIN "AlisFaturasi" ON "AlisDetay"."alisNo" = "AlisFaturasi"."alisNo"
        WHERE "AlisDetay"."urunNo" = urun
    LOOP
        -- Fatura tarihindeki (veya öncesindeki en yakın) döviz kuru
        SELECT "DovizKuru"."usdKuru" INTO kur
        FROM "DovizKuru"
        WHERE "DovizKuru"."paraBirimiNo" = kalem."paraBirimiNo"
          AND "DovizKuru"."tarih" <= kalem."faturaTarihi"
        ORDER BY "DovizKuru"."tarih" DESC
        LIMIT 1;

        IF kur IS NULL THEN
            RAISE EXCEPTION '% tarihli fatura için döviz kuru bulunamadı.', kalem."faturaTarihi";
        END IF;

        -- Faturadaki toplam ürün adedi (masrafları paylaştırmak için)
        SELECT SUM("AlisDetay"."miktar") INTO faturadakiAdet
        FROM "AlisDetay"
        WHERE "AlisDetay"."alisNo" = kalem."alisNo";

        toplamMaliyet := toplamMaliyet
            + (kalem."birimFiyat" * kalem."miktar"
               + (kalem."nakliyeUcreti" + kalem."gumrukUcreti") * kalem."miktar" / faturadakiAdet) * kur;
        toplamAdet := toplamAdet + kalem."miktar";
    END LOOP;

    IF toplamAdet = 0 THEN
        -- Ürün hiç alınmamışsa maliyet hesaplanamaz
        "maliyetUsd" := NULL;
        "birimKarUsd" := NULL;
        "karYuzdesi" := NULL;
    ELSE
        "maliyetUsd" := ROUND(toplamMaliyet / toplamAdet, 2);
        "birimKarUsd" := "satisFiyatiUsd" - "maliyetUsd";
        "karYuzdesi" := ROUND("birimKarUsd" * 100 / "maliyetUsd", 1);
    END IF;

    RETURN NEXT;
END;
$$
LANGUAGE "plpgsql";

-- Fonksiyon çağrısı:
-- SELECT * FROM "urunKari"(7);
