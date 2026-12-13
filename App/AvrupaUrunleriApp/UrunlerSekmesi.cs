using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace AvrupaUrunleriApp;

// "Ürünler" sekmesi: Arama, Ekleme, Güncelleme ve Silme işlemleri
//   Arama   -> "urunAra" fonksiyonu (tablo döndüren fonksiyon)
//   Ekleme  -> "urunEkle" fonksiyonu (üst tip + alt tip tablosuna ekleme)
//   Güncelleme -> UPDATE (fiyat değişirse tetikleyici FiyatGecmisi'ne yazar)
//   Silme   -> DELETE (alt tip ve fiyat geçmişi ON DELETE CASCADE ile silinir)
public partial class UrunlerSekmesi : UserControl
{
    private int seciliUrunNo = 0;           // 0 ise "yeni ürün" modundayız
    private decimal seciliUrunFiyati = 0;   // fiyat değişikliğini anlamak için

    public UrunlerSekmesi()
    {
        InitializeComponent();
    }

    // Ana pencere, veritabanı bağlantısı başarılı olunca bu metodu çağırır
    public void VerileriYukle()
    {
        try
        {
            KategorileriYukle();
            MarkalariYukle();
            FormuTemizle();
            UrunleriAra();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }


    // Bu sekmeye geri dönülünce listeyi yeniler (ör. satıştan sonra stoklar değişmiş olur)
    public void ListeyiYenile()
    {
        try
        {
            UrunleriAra();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }


    // =================================================================
    // Açılır listeler (Kategori, Marka)
    // =================================================================

    private void KategorileriYukle()
    {
        DataTable kategoriler = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "kategoriNo", "adi" FROM "Kategori" ORDER BY "adi"
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            kategoriler.Load(komut.ExecuteReader());
        }

        // Ürün formundaki kategori listesi
        cmbKategori.DisplayMember = "adi";
        cmbKategori.ValueMember = "kategoriNo";
        cmbKategori.DataSource = kategoriler;

        // Arama için liste: en başta "Tümü" seçeneği (kategoriNo = 0) bulunur
        DataTable aramaKategorileri = new DataTable();
        aramaKategorileri.Columns.Add("kategoriNo", typeof(int));
        aramaKategorileri.Columns.Add("adi", typeof(string));
        aramaKategorileri.Rows.Add(0, "Tümü");
        foreach (DataRow satir in kategoriler.Rows)
        {
            aramaKategorileri.Rows.Add(satir["kategoriNo"], satir["adi"]);
        }
        cmbAraKategori.DisplayMember = "adi";
        cmbAraKategori.ValueMember = "kategoriNo";
        cmbAraKategori.DataSource = aramaKategorileri;
    }

    private void MarkalariYukle()
    {
        DataTable markalar = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "markaNo", "adi" FROM "Marka" ORDER BY "adi"
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            markalar.Load(komut.ExecuteReader());
        }

        cmbMarka.DisplayMember = "adi";
        cmbMarka.ValueMember = "markaNo";
        cmbMarka.DataSource = markalar;
    }


    // =================================================================
    // ARAMA: "urunAra" fonksiyonu
    // =================================================================

    private void UrunleriAra()
    {
        DataTable urunler = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT * FROM "urunAra"(@aranan, @kategori)
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            komut.Parameters.Add("@aranan", NpgsqlDbType.Varchar).Value = txtAra.Text.Trim();

            // "Tümü" seçiliyse kategori NULL gönderilir (fonksiyon tüm kategorilerde arar)
            int kategoriNo = Convert.ToInt32(cmbAraKategori.SelectedValue);
            if (kategoriNo == 0)
                komut.Parameters.Add("@kategori", NpgsqlDbType.Integer).Value = DBNull.Value;
            else
                komut.Parameters.Add("@kategori", NpgsqlDbType.Integer).Value = kategoriNo;

            urunler.Load(komut.ExecuteReader());
        }

        dgvUrunler.DataSource = urunler;
        lblSonuc.Text = urunler.Rows.Count + " ürün";
    }

    // Tablo doldurulunca sütun başlıkları düzenlenir
    private void dgvUrunler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvUrunler.Columns.Count == 0) return;

        dgvUrunler.Columns["urunNo"].HeaderText = "No";
        dgvUrunler.Columns["barkod"].HeaderText = "Barkod";
        dgvUrunler.Columns["urunAdi"].HeaderText = "Ürün Adı";
        dgvUrunler.Columns["kategoriAdi"].HeaderText = "Kategori";
        dgvUrunler.Columns["markaAdi"].HeaderText = "Marka";
        dgvUrunler.Columns["satisFiyati"].HeaderText = "Fiyat ($)";
        dgvUrunler.Columns["stokMiktari"].HeaderText = "Stok";
        dgvUrunler.Columns["urunTipi"].HeaderText = "Tip";

        dgvUrunler.Columns["urunNo"].FillWeight = 35;
        dgvUrunler.Columns["barkod"].FillWeight = 95;
        dgvUrunler.Columns["urunAdi"].FillWeight = 210;
        dgvUrunler.Columns["satisFiyati"].FillWeight = 60;
        dgvUrunler.Columns["stokMiktari"].FillWeight = 40;
        dgvUrunler.Columns["urunTipi"].FillWeight = 30;
        dgvUrunler.Columns["satisFiyati"].DefaultCellStyle.Format = "N2";

        SatiriSec(seciliUrunNo);
    }

    private void btnAra_Click(object sender, EventArgs e)
    {
        try
        {
            UrunleriAra();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    // Arama kutusunda Enter'a basılınca arama yapılır
    private void txtAra_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnAra_Click(sender, e);
        }
    }

    private void btnTumunuGoster_Click(object sender, EventArgs e)
    {
        txtAra.Clear();
        cmbAraKategori.SelectedIndex = 0;
        btnAra_Click(sender, e);
    }


    // =================================================================
    // Seçilen ürünün bilgilerini forma getirme
    // (Kalıtım: üst tip "Urun" ile alt tip tabloları LEFT JOIN ile birleştirilir)
    // =================================================================

    private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;   // başlık satırına tıklandı

        int urunNo = Convert.ToInt32(dgvUrunler.Rows[e.RowIndex].Cells["urunNo"].Value);
        try
        {
            UrunuGoster(urunNo);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void UrunuGoster(int urunNo)
    {
        FormuTemizle();

        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "Urun"."barkod", "Urun"."adi", "Urun"."kategoriNo", "Urun"."markaNo",
                       "Urun"."satisFiyati", "Urun"."garantiSuresiAy", "Urun"."urunTipi",
                       "SesCihazi"."bluetoothSurumu", "SesCihazi"."pilOmruSaat", "SesCihazi"."gurultuEngelleme",
                       "KucukEvAleti"."gucWatt", "KucukEvAleti"."voltaj", "KucukEvAleti"."fisTipi",
                       "BilgisayarAksesuari"."baglantiTipi", "BilgisayarAksesuari"."klavyeDuzeni"
                FROM "Urun"
                LEFT JOIN "SesCihazi" ON "Urun"."urunNo" = "SesCihazi"."urunNo"
                LEFT JOIN "KucukEvAleti" ON "Urun"."urunNo" = "KucukEvAleti"."urunNo"
                LEFT JOIN "BilgisayarAksesuari" ON "Urun"."urunNo" = "BilgisayarAksesuari"."urunNo"
                WHERE "Urun"."urunNo" = @urunNo
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            komut.Parameters.Add("@urunNo", NpgsqlDbType.Integer).Value = urunNo;

            using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
            {
                if (!okuyucu.Read())
                {
                    MessageBox.Show("Ürün bulunamadı (silinmiş olabilir).", "Bilgi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Üst tip bilgileri
                txtBarkod.Text = okuyucu["barkod"].ToString().Trim();
                txtAdi.Text = okuyucu["adi"].ToString();
                cmbKategori.SelectedValue = okuyucu["kategoriNo"];
                cmbMarka.SelectedValue = okuyucu["markaNo"];
                nudFiyat.Value = (decimal)okuyucu["satisFiyati"];
                nudGaranti.Value = Convert.ToDecimal(okuyucu["garantiSuresiAy"]);
                cmbTip.SelectedIndex = "SEBD".IndexOf(okuyucu["urunTipi"].ToString());

                // Alt tip bilgileri (ürünün tipine ait olmayan sütunlar NULL gelir)
                txtBluetooth.Text = okuyucu["bluetoothSurumu"].ToString();
                txtPil.Text = okuyucu["pilOmruSaat"].ToString();
                chkGurultu.Checked = okuyucu["gurultuEngelleme"] is bool gurultuVar && gurultuVar;
                txtWatt.Text = okuyucu["gucWatt"].ToString();
                if (okuyucu["voltaj"] != DBNull.Value) txtVoltaj.Text = okuyucu["voltaj"].ToString();
                cmbFis.Text = okuyucu["fisTipi"].ToString();
                cmbBaglanti.SelectedIndex = cmbBaglanti.Items.IndexOf(okuyucu["baglantiTipi"].ToString());
                txtKlavye.Text = okuyucu["klavyeDuzeni"].ToString();
            }
        }

        seciliUrunNo = urunNo;
        seciliUrunFiyati = nudFiyat.Value;
        ModuAyarla();
        FiyatGecmisiniYukle(urunNo);
    }

    private void FiyatGecmisiniYukle(int urunNo)
    {
        DataTable gecmis = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            string sql = """
                SELECT "eskiFiyat", "yeniFiyat", "degisiklikTarihi"
                FROM "FiyatGecmisi"
                WHERE "urunNo" = @urunNo
                ORDER BY "degisiklikTarihi" DESC
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            komut.Parameters.Add("@urunNo", NpgsqlDbType.Integer).Value = urunNo;
            gecmis.Load(komut.ExecuteReader());
        }
        dgvFiyatGecmisi.DataSource = gecmis;
    }

    private void dgvFiyatGecmisi_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvFiyatGecmisi.Columns.Count == 0) return;

        dgvFiyatGecmisi.Columns["eskiFiyat"].HeaderText = "Eski Fiyat";
        dgvFiyatGecmisi.Columns["yeniFiyat"].HeaderText = "Yeni Fiyat";
        dgvFiyatGecmisi.Columns["degisiklikTarihi"].HeaderText = "Değişiklik Tarihi";
        dgvFiyatGecmisi.Columns["degisiklikTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        dgvFiyatGecmisi.Columns["degisiklikTarihi"].FillWeight = 150;
        dgvFiyatGecmisi.ClearSelection();
    }


    // =================================================================
    // EKLEME: "urunEkle" fonksiyonu
    // Fonksiyon ürünü önce üst tip "Urun" tablosuna ekler, sonra tipine
    // göre alt tip tablosuna ekler ve yeni ürünün numarasını döndürür.
    // =================================================================

    private void btnEkle_Click(object sender, EventArgs e)
    {
        if (!FormuKontrolEt()) return;

        try
        {
            int yeniUrunNo;
            using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                baglanti.Open();
                string sql = """
                    SELECT "urunEkle"(@barkod, @adi, @kategori, @marka, @fiyat, @garanti, @tip,
                                      @bluetooth, @pilSaat, @gurultu,
                                      @watt, @volt, @fis,
                                      @baglanti, @klavye)
                    """;
                NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
                UstTipParametreleriniEkle(komut);
                komut.Parameters.Add("@tip", NpgsqlDbType.Varchar).Value = SeciliTip();
                // Alt tip parametreleri (fonksiyon yalnızca ürünün tipine ait olanları kullanır)
                komut.Parameters.Add("@bluetooth", NpgsqlDbType.Varchar).Value = MetinDegeri(txtBluetooth.Text);
                komut.Parameters.Add("@pilSaat", NpgsqlDbType.Integer).Value = SayiDegeri(txtPil.Text);
                komut.Parameters.Add("@gurultu", NpgsqlDbType.Boolean).Value = chkGurultu.Checked;
                komut.Parameters.Add("@watt", NpgsqlDbType.Integer).Value = SayiDegeri(txtWatt.Text);
                komut.Parameters.Add("@volt", NpgsqlDbType.Varchar).Value = MetinDegeri(txtVoltaj.Text);
                komut.Parameters.Add("@fis", NpgsqlDbType.Varchar).Value = MetinDegeri(cmbFis.Text);
                komut.Parameters.Add("@baglanti", NpgsqlDbType.Varchar).Value = MetinDegeri(cmbBaglanti.Text);
                komut.Parameters.Add("@klavye", NpgsqlDbType.Varchar).Value = MetinDegeri(txtKlavye.Text);

                yeniUrunNo = Convert.ToInt32(komut.ExecuteScalar());
            }

            MessageBox.Show("Ürün eklendi. Yeni ürün numarası: " + yeniUrunNo, "Ekleme",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Yeni ürün listede görünsün ve seçili olsun
            txtAra.Clear();
            cmbAraKategori.SelectedIndex = 0;
            UrunuGoster(yeniUrunNo);
            UrunleriAra();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }


    // =================================================================
    // GÜNCELLEME: önce üst tip "Urun", sonra alt tip tablosu.
    // İki UPDATE işlemi tek bir transaction içinde yapılır.
    // Satış fiyatı değişirse "urunFiyatiDegistiginde" tetikleyicisi
    // eski ve yeni fiyatı "FiyatGecmisi" tablosuna yazar.
    // =================================================================

    private void btnGuncelle_Click(object sender, EventArgs e)
    {
        if (seciliUrunNo == 0) return;
        if (!FormuKontrolEt()) return;

        try
        {
            using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                baglanti.Open();
                using (NpgsqlTransaction islem = baglanti.BeginTransaction())
                {
                    // 1) Üst tip
                    string sql = """
                        UPDATE "Urun"
                        SET "barkod" = @barkod, "adi" = @adi, "kategoriNo" = @kategori, "markaNo" = @marka,
                            "satisFiyati" = @fiyat, "garantiSuresiAy" = @garanti
                        WHERE "urunNo" = @urunNo
                        """;
                    NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti, islem);
                    UstTipParametreleriniEkle(komut);
                    komut.Parameters.Add("@urunNo", NpgsqlDbType.Integer).Value = seciliUrunNo;
                    komut.ExecuteNonQuery();

                    // 2) Alt tip
                    AltTipiGuncelle(baglanti, islem);

                    islem.Commit();   // hata olursa Commit'e gelinmez, değişiklikler geri alınır
                }
            }

            string mesaj = "Ürün güncellendi.";
            if (nudFiyat.Value != seciliUrunFiyati)
            {
                mesaj += "\n\nSatış fiyatı değiştiği için eski ve yeni fiyat, tetikleyici tarafından " +
                         "\"FiyatGecmisi\" tablosuna kaydedildi.";
            }
            MessageBox.Show(mesaj, "Güncelleme", MessageBoxButtons.OK, MessageBoxIcon.Information);

            UrunuGoster(seciliUrunNo);
            UrunleriAra();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void AltTipiGuncelle(NpgsqlConnection baglanti, NpgsqlTransaction islem)
    {
        string tip = SeciliTip();
        NpgsqlCommand komut;

        if (tip == "S")
        {
            string sql = """
                UPDATE "SesCihazi"
                SET "bluetoothSurumu" = @bluetooth, "pilOmruSaat" = @pilSaat, "gurultuEngelleme" = @gurultu
                WHERE "urunNo" = @urunNo
                """;
            komut = new NpgsqlCommand(sql, baglanti, islem);
            komut.Parameters.Add("@bluetooth", NpgsqlDbType.Varchar).Value = MetinDegeri(txtBluetooth.Text);
            komut.Parameters.Add("@pilSaat", NpgsqlDbType.Integer).Value = SayiDegeri(txtPil.Text);
            komut.Parameters.Add("@gurultu", NpgsqlDbType.Boolean).Value = chkGurultu.Checked;
        }
        else if (tip == "E")
        {
            string sql = """
                UPDATE "KucukEvAleti"
                SET "gucWatt" = @watt, "voltaj" = @volt, "fisTipi" = @fis
                WHERE "urunNo" = @urunNo
                """;
            komut = new NpgsqlCommand(sql, baglanti, islem);
            komut.Parameters.Add("@watt", NpgsqlDbType.Integer).Value = SayiDegeri(txtWatt.Text);
            komut.Parameters.Add("@volt", NpgsqlDbType.Varchar).Value = MetinDegeri(txtVoltaj.Text);
            komut.Parameters.Add("@fis", NpgsqlDbType.Varchar).Value = MetinDegeri(cmbFis.Text);
        }
        else if (tip == "B")
        {
            string sql = """
                UPDATE "BilgisayarAksesuari"
                SET "baglantiTipi" = @baglanti, "klavyeDuzeni" = @klavye
                WHERE "urunNo" = @urunNo
                """;
            komut = new NpgsqlCommand(sql, baglanti, islem);
            komut.Parameters.Add("@baglanti", NpgsqlDbType.Varchar).Value = MetinDegeri(cmbBaglanti.Text);
            komut.Parameters.Add("@klavye", NpgsqlDbType.Varchar).Value = MetinDegeri(txtKlavye.Text);
        }
        else
        {
            return;   // 'D' (Diğer): alt tip tablosu yok
        }

        komut.Parameters.Add("@urunNo", NpgsqlDbType.Integer).Value = seciliUrunNo;
        komut.ExecuteNonQuery();
    }


    // =================================================================
    // SİLME: alt tip kaydı ve fiyat geçmişi ON DELETE CASCADE ile silinir.
    // Satış veya alış kaydı olan ürün silinemez (yabancı anahtar engeller).
    // =================================================================

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (seciliUrunNo == 0) return;

        DialogResult cevap = MessageBox.Show(
            "\"" + txtAdi.Text + "\" ürünü silinsin mi?\n\n" +
            "(Alt tip bilgileri ve fiyat geçmişi de silinir.)",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap != DialogResult.Yes) return;

        try
        {
            using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
            {
                baglanti.Open();
                string sql = """
                    DELETE FROM "Urun" WHERE "urunNo" = @urunNo
                    """;
                NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
                komut.Parameters.Add("@urunNo", NpgsqlDbType.Integer).Value = seciliUrunNo;
                komut.ExecuteNonQuery();
            }

            MessageBox.Show("Ürün silindi.", "Silme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            UrunleriAra();
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }


    // =================================================================
    // Form yardımcıları
    // =================================================================

    private void btnYeni_Click(object sender, EventArgs e)
    {
        FormuTemizle();
    }

    private void FormuTemizle()
    {
        seciliUrunNo = 0;
        seciliUrunFiyati = 0;

        txtBarkod.Clear();
        txtAdi.Clear();
        SecimiKaldir(cmbKategori);
        SecimiKaldir(cmbMarka);
        nudFiyat.Value = 0;
        nudGaranti.Value = 0;
        cmbTip.SelectedIndex = -1;

        txtBluetooth.Clear();
        txtPil.Clear();
        chkGurultu.Checked = false;
        txtWatt.Clear();
        txtVoltaj.Text = "220-240V";
        cmbFis.Text = "";
        cmbBaglanti.SelectedIndex = -1;
        txtKlavye.Clear();

        dgvFiyatGecmisi.DataSource = null;
        dgvUrunler.ClearSelection();
        ModuAyarla();
    }

    // Veriye bağlı (DataSource) açılır listede seçimi kaldırır.
    // İlk atamada liste kendi ilk satırına geri dönebildiği için atama iki kez yapılır.
    private static void SecimiKaldir(ComboBox liste)
    {
        liste.SelectedIndex = -1;
        liste.SelectedIndex = -1;
    }

    // Yeni ürün modunda yalnızca "Ekle", seçili üründe "Güncelle" ve "Sil" kullanılır.
    // Ürün tipi sonradan değiştirilemez (alt tip tablosu değişmiş olurdu).
    private void ModuAyarla()
    {
        bool yeniUrun = seciliUrunNo == 0;
        btnEkle.Enabled = yeniUrun;
        btnGuncelle.Enabled = !yeniUrun;
        btnSil.Enabled = !yeniUrun;
        cmbTip.Enabled = yeniUrun;
        grpUrunBilgileri.Text = yeniUrun ? "Yeni Ürün" : "Ürün Bilgileri (No: " + seciliUrunNo + ")";
    }

    // Ürün tipine göre ilgili alt tip alanları gösterilir
    private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
    {
        string tip = SeciliTip();
        pnlSes.Visible = tip == "S";
        pnlEv.Visible = tip == "E";
        pnlBilgisayar.Visible = tip == "B";
        lblAltTipYok.Visible = tip == "" || tip == "D";

        if (tip == "D")
            lblAltTipYok.Text = "\"Diğer\" tipindeki ürünlerin alt tip tablosu yoktur (kısmi bütünlük).";
        else
            lblAltTipYok.Text = "Önce ürün tipini seçiniz.";
    }

    // Seçili ürün tipinin kodu: "S", "E", "B", "D" (seçim yoksa "")
    private string SeciliTip()
    {
        if (cmbTip.SelectedIndex < 0) return "";
        return cmbTip.Text.Substring(0, 1);
    }

    // Ekleme ve güncellemede ortak olan üst tip parametreleri
    private void UstTipParametreleriniEkle(NpgsqlCommand komut)
    {
        komut.Parameters.Add("@barkod", NpgsqlDbType.Varchar).Value = txtBarkod.Text.Trim();
        komut.Parameters.Add("@adi", NpgsqlDbType.Varchar).Value = txtAdi.Text.Trim();
        komut.Parameters.Add("@kategori", NpgsqlDbType.Integer).Value = cmbKategori.SelectedValue;
        komut.Parameters.Add("@marka", NpgsqlDbType.Integer).Value = cmbMarka.SelectedValue;
        komut.Parameters.Add("@fiyat", NpgsqlDbType.Numeric).Value = nudFiyat.Value;
        komut.Parameters.Add("@garanti", NpgsqlDbType.Integer).Value = (int)nudGaranti.Value;
    }

    // Uygulama tarafında yalnızca basit kontroller yapılır;
    // asıl kurallar (CHECK, NOT NULL, UNIQUE) veritabanındadır.
    private bool FormuKontrolEt()
    {
        string eksikler = "";
        if (txtBarkod.Text.Trim() == "") eksikler += "- Barkod boş olamaz.\n";
        if (txtAdi.Text.Trim() == "") eksikler += "- Ürün adı boş olamaz.\n";
        if (cmbKategori.SelectedIndex < 0) eksikler += "- Kategori seçiniz.\n";
        if (cmbMarka.SelectedIndex < 0) eksikler += "- Marka seçiniz.\n";
        if (cmbTip.SelectedIndex < 0) eksikler += "- Ürün tipi seçiniz.\n";

        string tip = SeciliTip();
        if (tip == "S" && !SayiMi(txtPil.Text)) eksikler += "- Pil ömrü tam sayı olmalıdır.\n";
        if (tip == "E" && !SayiMi(txtWatt.Text)) eksikler += "- Güç (watt) tam sayı olmalıdır.\n";

        if (eksikler != "")
        {
            MessageBox.Show("Lütfen bilgileri kontrol ediniz:\n\n" + eksikler, "Eksik Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    // Boş metin veya tam sayı ise doğru
    private static bool SayiMi(string metin)
    {
        return metin.Trim() == "" || int.TryParse(metin.Trim(), out _);
    }

    // Boş bırakılan alan veritabanına NULL olarak gönderilir
    private static object MetinDegeri(string metin)
    {
        if (metin.Trim() == "") return DBNull.Value;
        return metin.Trim();
    }

    private static object SayiDegeri(string metin)
    {
        if (metin.Trim() == "") return DBNull.Value;
        return int.Parse(metin.Trim());
    }

    // Listede verilen ürünün satırını seçili gösterir
    private void SatiriSec(int urunNo)
    {
        dgvUrunler.ClearSelection();
        if (urunNo == 0) return;

        foreach (DataGridViewRow satir in dgvUrunler.Rows)
        {
            if (Convert.ToInt32(satir.Cells["urunNo"].Value) == urunNo)
            {
                satir.Selected = true;
                dgvUrunler.FirstDisplayedScrollingRowIndex = satir.Index;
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
