using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace AvrupaUrunleriApp;

// "Satış" sekmesi: "satisYap" saklı yordamı (stored procedure) CALL ile çağrılır.
// Satış sırasında veritabanındaki tetikleyiciler:
//   - stoğu kontrol eder ve satılan miktarı stoktan düşer,
//   - satışın toplam tutarını hesaplar,
//   - garanti süresi olan ürün için garanti kaydı oluşturur.
public partial class SatisSekmesi : UserControl
{
    private decimal tutar = 0;   // seçilen ürünün fiyatı x adet (ekranda bilgi amaçlı)

    public SatisSekmesi()
    {
        InitializeComponent();
    }

    // Ana pencere açılışta ve bu sekmeye her geçildiğinde çağırır
    // (başka sekmede eklenen ürünler ve değişen stoklar görünsün diye)
    public void VerileriYukle()
    {
        try
        {
            MusterileriYukle();
            UrunleriYukle();
            SatislariListele();
            FormuTemizle();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }


    // =================================================================
    // Açılır listeler
    // =================================================================

    private void MusterileriYukle()
    {
        DataTable musteriler = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "musteriNo", "adi" || ' ' || "soyadi" || '  (' || "telefon" || ')' AS "gorunen"
                FROM "Musteri"
                ORDER BY "adi", "soyadi"
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            musteriler.Load(komut.ExecuteReader());
        }

        // En başta "kayıtsız müşteri" seçeneği (musteriNo = 0 -> veritabanına NULL gider)
        DataTable liste = new DataTable();
        liste.Columns.Add("musteriNo", typeof(int));
        liste.Columns.Add("gorunen", typeof(string));
        liste.Rows.Add(0, "(Kayıtsız müşteri - peşin satış)");
        foreach (DataRow satir in musteriler.Rows)
        {
            liste.Rows.Add(satir["musteriNo"], satir["gorunen"]);
        }

        cmbMusteri.DisplayMember = "gorunen";
        cmbMusteri.ValueMember = "musteriNo";
        cmbMusteri.DataSource = liste;
    }

    private void UrunleriYukle()
    {
        DataTable urunler = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "urunNo", "satisFiyati", "stokMiktari",
                       "adi" || '  -  stok: ' || "stokMiktari" AS "gorunen"
                FROM "Urun"
                ORDER BY "adi"
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            urunler.Load(komut.ExecuteReader());
        }

        cmbUrun.DisplayMember = "gorunen";
        cmbUrun.ValueMember = "urunNo";
        cmbUrun.DataSource = urunler;
    }


    // =================================================================
    // Tutar ve kalan borç (yalnızca ekranda bilgi; asıl hesap veritabanında)
    // =================================================================

    private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
    {
        TutariHesapla();
    }

    private void nudAdet_ValueChanged(object sender, EventArgs e)
    {
        TutariHesapla();
    }

    private void nudOdenen_ValueChanged(object sender, EventArgs e)
    {
        KalaniGoster();
    }

    private void TutariHesapla()
    {
        DataRowView urun = cmbUrun.SelectedItem as DataRowView;
        if (urun == null)
        {
            lblUrunBilgi.Text = "";
            tutar = 0;
        }
        else
        {
            decimal fiyat = (decimal)urun["satisFiyati"];
            lblUrunBilgi.Text = "Birim fiyat: $" + fiyat.ToString("N2") + "      Stok: " + urun["stokMiktari"];
            tutar = fiyat * nudAdet.Value;
        }

        lblTutarDeger.Text = tutar.ToString("N2");
        nudOdenen.Value = tutar;   // varsayılan: tamamı ödenir
        KalaniGoster();
    }

    private void KalaniGoster()
    {
        decimal kalan = tutar - nudOdenen.Value;
        if (tutar == 0)
        {
            lblKalan.Text = "";
        }
        else if (kalan > 0)
        {
            lblKalan.Text = "Kalan $" + kalan.ToString("N2") + " müşterinin borcu olarak yazılır (veresiye).";
            lblKalan.ForeColor = Color.DarkRed;
        }
        else if (kalan < 0)
        {
            lblKalan.Text = "Ödenen tutar satış tutarından fazla!";
            lblKalan.ForeColor = Color.DarkRed;
        }
        else
        {
            lblKalan.Text = "Tutarın tamamı ödeniyor.";
            lblKalan.ForeColor = Color.DarkGreen;
        }
    }


    // =================================================================
    // SATIŞ: CALL "satisYap"(...)
    // Yordam; Satis, SatisDetay ve (ödeme varsa) Odeme tablolarına ekler.
    // Bir hata olursa (ör. yetersiz stok) yapılan tüm işlemler geri alınır.
    // =================================================================

    private void btnSatisYap_Click(object sender, EventArgs e)
    {
        DataRowView urun = cmbUrun.SelectedItem as DataRowView;
        if (urun == null)
        {
            MessageBox.Show("Lütfen satılacak ürünü seçiniz.", "Eksik Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            int satisNo;
            using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                baglanti.Open();
                // Son parametre INOUT: yeni satışın numarası bu parametre ile geri döner
                string sql = """
                    CALL "satisYap"(@musteri, @urun, @adet, @odenen, @odemeSekli, NULL)
                    """;
                NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);

                int musteriNo = Convert.ToInt32(cmbMusteri.SelectedValue);
                if (musteriNo == 0)
                    komut.Parameters.Add("@musteri", NpgsqlDbType.Integer).Value = DBNull.Value;   // kayıtsız müşteri
                else
                    komut.Parameters.Add("@musteri", NpgsqlDbType.Integer).Value = musteriNo;

                komut.Parameters.Add("@urun", NpgsqlDbType.Integer).Value = (int)urun["urunNo"];
                komut.Parameters.Add("@adet", NpgsqlDbType.Integer).Value = (int)nudAdet.Value;
                komut.Parameters.Add("@odenen", NpgsqlDbType.Numeric).Value = nudOdenen.Value;
                komut.Parameters.Add("@odemeSekli", NpgsqlDbType.Varchar).Value = cmbOdemeTuru.Text;

                satisNo = Convert.ToInt32(komut.ExecuteScalar());
            }

            UrunleriYukle();      // stoklar değişti
            SatislariListele();
            FormuTemizle();
            SatiriSec(satisNo);

            SatisSonucunuGoster(satisNo);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    // Satıştan sonra veritabanının (tetikleyicilerin) ne yaptığını gösterir
    private void SatisSonucunuGoster(int satisNo)
    {
        string mesaj;
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "Satis"."toplamTutar",
                       COALESCE((SELECT SUM("Odeme"."tutar") FROM "Odeme"
                                 WHERE "Odeme"."satisNo" = "Satis"."satisNo"), 0) AS "odenen",
                       "Urun"."adi", "Urun"."stokMiktari",
                       to_char("Garanti"."baslangicTarihi", 'DD.MM.YYYY') AS "garantiBaslangic",
                       to_char("Garanti"."bitisTarihi", 'DD.MM.YYYY') AS "garantiBitis"
                FROM "Satis"
                INNER JOIN "SatisDetay" ON "Satis"."satisNo" = "SatisDetay"."satisNo"
                INNER JOIN "Urun" ON "SatisDetay"."urunNo" = "Urun"."urunNo"
                LEFT JOIN "Garanti" ON "SatisDetay"."satisDetayNo" = "Garanti"."satisDetayNo"
                WHERE "Satis"."satisNo" = @satisNo
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            komut.Parameters.Add("@satisNo", NpgsqlDbType.Integer).Value = satisNo;

            using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
            {
                okuyucu.Read();
                decimal toplam = (decimal)okuyucu["toplamTutar"];
                decimal odenen = (decimal)okuyucu["odenen"];

                mesaj = "Satış yapıldı. Satış No: " + satisNo + "\n\n" +
                        "Toplam tutar: $" + toplam.ToString("N2") + "\n" +
                        "Ödenen: $" + odenen.ToString("N2") + "\n" +
                        "Kalan borç: $" + (toplam - odenen).ToString("N2") + "\n\n" +
                        "Tetikleyicilerin yaptıkları:\n" +
                        "- Satış toplamı hesaplandı\n" +
                        "- " + okuyucu["adi"] + " stoğu düşüldü, yeni stok: " + okuyucu["stokMiktari"] + "\n";

                if (okuyucu["garantiBitis"] != DBNull.Value)
                {
                    mesaj += "- Garanti kaydı oluşturuldu: " +
                             okuyucu["garantiBaslangic"] + " - " + okuyucu["garantiBitis"];
                }
                else
                {
                    mesaj += "- Ürünün garantisi olmadığı için garanti kaydı oluşturulmadı";
                }
            }
        }

        MessageBox.Show(mesaj, "Satış", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }


    // =================================================================
    // Satış listesi (sorgu Veritabani.SatisListesi içindedir;
    // Müşteriler sekmesi de aynı sorguyu kullanır)
    // =================================================================

    private void SatislariListele()
    {
        dgvSatislar.DataSource = Veritabani.SatisListesi(0);   // 0: tüm satışlar
    }

    private void dgvSatislar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        SatisSutunlariniDuzenle(dgvSatislar);
    }

    // Satış listesinin sütun başlıkları ve biçimleri (Müşteriler sekmesi de kullanır)
    public static void SatisSutunlariniDuzenle(DataGridView tablo)
    {
        if (tablo.Columns.Count == 0) return;

        tablo.Columns["satisNo"].HeaderText = "No";
        tablo.Columns["satisTarihi"].HeaderText = "Tarih";
        tablo.Columns["musteri"].HeaderText = "Müşteri";
        tablo.Columns["urunler"].HeaderText = "Ürünler";
        tablo.Columns["toplamTutar"].HeaderText = "Toplam ($)";
        tablo.Columns["odenen"].HeaderText = "Ödenen ($)";
        tablo.Columns["iade"].HeaderText = "İade ($)";
        tablo.Columns["kalan"].HeaderText = "Kalan ($)";

        tablo.Columns["satisNo"].FillWeight = 35;
        tablo.Columns["satisTarihi"].FillWeight = 95;
        tablo.Columns["musteri"].FillWeight = 90;
        tablo.Columns["urunler"].FillWeight = 190;
        tablo.Columns["satisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        foreach (string sutun in new[] { "toplamTutar", "odenen", "iade", "kalan" })
        {
            tablo.Columns[sutun].FillWeight = 60;
            tablo.Columns[sutun].DefaultCellStyle.Format = "N2";
        }
        tablo.ClearSelection();
    }


    // =================================================================
    // Yardımcılar
    // =================================================================

    private void FormuTemizle()
    {
        cmbMusteri.SelectedIndex = 0;          // kayıtsız müşteri
        cmbUrun.SelectedIndex = -1;            // veriye bağlı listede seçim iki kez kaldırılır
        cmbUrun.SelectedIndex = -1;
        nudAdet.Value = 1;
        cmbOdemeTuru.SelectedIndex = 0;        // Nakit
        TutariHesapla();
    }

    private void SatiriSec(int satisNo)
    {
        dgvSatislar.ClearSelection();
        foreach (DataGridViewRow satir in dgvSatislar.Rows)
        {
            if (Convert.ToInt32(satir.Cells["satisNo"].Value) == satisNo)
            {
                satir.Selected = true;
                break;
            }
        }
    }

    private void HataGoster(Exception hata)
    {
        MessageBox.Show(Veritabani.HataMesaji(hata), "Veritabanı Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
