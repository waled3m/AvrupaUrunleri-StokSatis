using System.Data;
using Npgsql;

namespace AvrupaUrunleriApp;

// "Kâr Raporu" sekmesi: her ürün için "urunKari" fonksiyonu çağrılır.
// Fonksiyon; satış fiyatını, ortalama maliyeti (döviz kuru, nakliye ve gümrük payı dahil),
// birim kârı ve kâr yüzdesini USD olarak döndürür.
public partial class KarRaporuSekmesi : UserControl
{
    public KarRaporuSekmesi()
    {
        InitializeComponent();
    }

    // Ana pencere açılışta ve bu sekmeye her geçildiğinde çağırır
    // (fiyat değişince veya yeni ürün eklenince rapor güncel olsun)
    public void VerileriYukle()
    {
        try
        {
            RaporuOlustur();
        }
        catch (Exception hata)
        {
            MessageBox.Show(Veritabani.HataMesaji(hata), "Veritabanı Hatası",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RaporuOlustur()
    {
        DataTable rapor = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            // Tablo döndüren "urunKari" fonksiyonu her ürün için çağrılır (LATERAL:
            // fonksiyona o satırdaki ürünün numarası verilir)
            string sql = """
                SELECT "Urun"."urunNo", "Urun"."adi", "Kategori"."adi" AS "kategori",
                       "kar"."satisFiyatiUsd", "kar"."maliyetUsd", "kar"."birimKarUsd", "kar"."karYuzdesi"
                FROM "Urun"
                INNER JOIN "Kategori" ON "Urun"."kategoriNo" = "Kategori"."kategoriNo"
                CROSS JOIN LATERAL "urunKari"("Urun"."urunNo") AS "kar"
                ORDER BY "kar"."karYuzdesi" DESC NULLS LAST
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            rapor.Load(komut.ExecuteReader());
        }

        dgvKar.DataSource = rapor;

        // Özet: maliyeti hesaplanabilen (en az bir kez alınmış) ürünlerin ortalama kâr oranı
        object ortalama = rapor.Compute("AVG(karYuzdesi)", "karYuzdesi IS NOT NULL");
        int hesaplanan = rapor.Select("karYuzdesi IS NOT NULL").Length;
        lblOzet.Text = rapor.Rows.Count + " ürün  -  Ortalama kâr oranı: %" +
                       (ortalama == DBNull.Value ? "-" : ((decimal)ortalama).ToString("N1")) +
                       (hesaplanan < rapor.Rows.Count
                           ? "  (" + (rapor.Rows.Count - hesaplanan) + " ürün hiç alınmadığı için maliyeti hesaplanamadı)"
                           : "");
    }

    private void dgvKar_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvKar.Columns.Count == 0) return;

        dgvKar.Columns["urunNo"].HeaderText = "No";
        dgvKar.Columns["adi"].HeaderText = "Ürün";
        dgvKar.Columns["kategori"].HeaderText = "Kategori";
        dgvKar.Columns["satisFiyatiUsd"].HeaderText = "Satış Fiyatı ($)";
        dgvKar.Columns["maliyetUsd"].HeaderText = "Ortalama Maliyet ($)";
        dgvKar.Columns["birimKarUsd"].HeaderText = "Birim Kâr ($)";
        dgvKar.Columns["karYuzdesi"].HeaderText = "Kâr (%)";

        dgvKar.Columns["urunNo"].FillWeight = 30;
        dgvKar.Columns["adi"].FillWeight = 200;
        dgvKar.Columns["kategori"].FillWeight = 110;
        foreach (string sutun in new[] { "satisFiyatiUsd", "maliyetUsd", "birimKarUsd" })
        {
            dgvKar.Columns[sutun].FillWeight = 70;
            dgvKar.Columns[sutun].DefaultCellStyle.Format = "N2";
        }
        dgvKar.Columns["karYuzdesi"].FillWeight = 55;
        dgvKar.Columns["karYuzdesi"].DefaultCellStyle.Format = "N1";
        dgvKar.ClearSelection();
    }

    // Zarar eden ürün (birim kâr < 0) kırmızı gösterilir
    private void dgvKar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        string sutun = dgvKar.Columns[e.ColumnIndex].Name;
        if ((sutun == "birimKarUsd" || sutun == "karYuzdesi") && e.Value is decimal deger && deger < 0)
        {
            e.CellStyle.ForeColor = Color.Red;
        }
    }
}
