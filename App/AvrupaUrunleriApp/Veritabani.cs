using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace AvrupaUrunleriApp;

// Veritabanı bağlantısı: tüm ekranlar bağlantıyı bu sınıftan alır.
// Parola koda yazılmaz; Npgsql parolayı Windows'ta
// %APPDATA%\postgresql\pgpass.conf dosyasından kendisi okur.
static class Veritabani
{
    private const string BaglantiCumlesi =
        "Host=localhost;Port=5432;Database=AvrupaUrunleri;Username=postgres";

    // Yeni bir bağlantı nesnesi döndürür (açmak ve kapatmak çağıran ekranın işidir)
    public static NpgsqlConnection BaglantiGetir()
    {
        return new NpgsqlConnection(BaglantiCumlesi);
    }

    // Bağlantıyı dener ve "Urun" tablosundaki kayıt sayısını döndürür
    // (uygulama açılırken kullanılır; hata olursa istisna fırlatır)
    public static long BaglantiyiTestEt()
    {
        using (NpgsqlConnection baglanti = BaglantiGetir())
        {
            baglanti.Open();

            string sql = "SELECT COUNT(*) FROM \"Urun\"";
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            return (long)komut.ExecuteScalar();
        }
    }

    // Satış listesi (Satış ve Müşteriler sekmeleri kullanır). musteriNo = 0 ise tüm satışlar.
    // Kalan = toplam tutar - ödemeler - iade edilen ürünlerin tutarı
    // ("musteriBorcu" fonksiyonu ile aynı hesap, satış bazında)
    public static DataTable SatisListesi(int musteriNo)
    {
        DataTable satislar = new DataTable();
        using (NpgsqlConnection baglanti = BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "Satis"."satisNo", "Satis"."satisTarihi",
                       COALESCE("Musteri"."adi" || ' ' || "Musteri"."soyadi", '(Kayıtsız)') AS "musteri",
                       (SELECT string_agg("Urun"."adi" || ' x' || "SatisDetay"."miktar", ', ')
                        FROM "SatisDetay"
                        INNER JOIN "Urun" ON "SatisDetay"."urunNo" = "Urun"."urunNo"
                        WHERE "SatisDetay"."satisNo" = "Satis"."satisNo") AS "urunler",
                       "Satis"."toplamTutar",
                       COALESCE((SELECT SUM("Odeme"."tutar") FROM "Odeme"
                                 WHERE "Odeme"."satisNo" = "Satis"."satisNo"), 0) AS "odenen",
                       COALESCE((SELECT SUM("Iade"."miktar" * "SatisDetay"."birimFiyat") FROM "Iade"
                                 INNER JOIN "SatisDetay" ON "Iade"."satisDetayNo" = "SatisDetay"."satisDetayNo"
                                 WHERE "SatisDetay"."satisNo" = "Satis"."satisNo"), 0) AS "iade"
                FROM "Satis"
                LEFT JOIN "Musteri" ON "Satis"."musteriNo" = "Musteri"."musteriNo"
                WHERE @musteriNo = 0 OR "Satis"."musteriNo" = @musteriNo
                ORDER BY "Satis"."satisNo" DESC
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            komut.Parameters.Add("@musteriNo", NpgsqlDbType.Integer).Value = musteriNo;
            satislar.Load(komut.ExecuteReader());
        }

        satislar.Columns.Add("kalan", typeof(decimal), "toplamTutar - odenen - iade");
        return satislar;
    }

    // Veritabanından gelen hatayı kullanıcıya gösterilecek Türkçe mesaja çevirir.
    // Kısıt (constraint) hataları SqlState koduna göre ayırt edilir;
    // fonksiyon ve tetikleyicilerdeki RAISE EXCEPTION mesajları olduğu gibi gösterilir.
    public static string HataMesaji(Exception hata)
    {
        if (hata is PostgresException pgHata)
        {
            switch (pgHata.SqlState)
            {
                case PostgresErrorCodes.UniqueViolation:       // 23505
                    return "Bu değer zaten kayıtlı, tekrar girilemez.\n(Kısıt: " + pgHata.ConstraintName + ")";
                case PostgresErrorCodes.ForeignKeyViolation:   // 23503
                    return "Bu kayıt \"" + pgHata.TableName + "\" tablosundaki kayıtlarla ilişkili olduğu için " +
                           "silinemez veya değiştirilemez.\n(Kısıt: " + pgHata.ConstraintName + ")";
                case PostgresErrorCodes.CheckViolation:        // 23514
                    return "Girilen değer veritabanı kuralına uymuyor.\n(Kısıt: " + pgHata.ConstraintName + ")";
                case PostgresErrorCodes.NotNullViolation:      // 23502
                    return "Zorunlu bir alan boş bırakıldı: " + pgHata.ColumnName;
                default:
                    return pgHata.MessageText;
            }
        }
        return hata.Message;
    }
}
