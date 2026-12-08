using System.Data;
using Npgsql;
using NpgsqlTypes;

namespace AvrupaUrunleriApp;

// "Müşteriler" sekmesi: müşteri listesi ve borçları.
// Her müşterinin borcu "musteriBorcu" fonksiyonu ile hesaplanır:
//   borç = satışların toplamı - ödemeler - iade edilen ürünlerin tutarı
public partial class MusterilerSekmesi : UserControl
{
    public MusterilerSekmesi()
    {
        InitializeComponent();
    }

    // Ana pencere açılışta ve bu sekmeye her geçildiğinde çağırır
    public void VerileriYukle()
    {
        try
        {
            MusterileriListele();
            dgvMusteriSatislari.DataSource = null;
            grpMusteriSatislari.Text = "Seçilen müşterinin satışları";
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void MusterileriListele()
    {
        DataTable musteriler = new DataTable();
        using (NpgsqlConnection baglanti = Veritabani.BaglantiGetir())
        {
            baglanti.Open();
            // "musteriBorcu" fonksiyonu her müşteri için SELECT içinde çağrılır
            string sql = """
                SELECT "musteriNo", "adi" || ' ' || "soyadi" AS "adSoyad", "telefon", "sehir",
                       "musteriBorcu"("musteriNo") AS "borc"
                FROM "Musteri"
                WHERE ("adi" || ' ' || "soyadi" ILIKE '%' || @aranan || '%'
                       OR "telefon" LIKE '%' || @aranan || '%')
                  AND (@yalnizcaBorclu = FALSE OR "musteriBorcu"("musteriNo") > 0)
                ORDER BY "adi", "soyadi"
                """;
            NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti);
            komut.Parameters.Add("@aranan", NpgsqlDbType.Varchar).Value = txtAra.Text.Trim();
            komut.Parameters.Add("@yalnizcaBorclu", NpgsqlDbType.Boolean).Value = chkBorclu.Checked;
            musteriler.Load(komut.ExecuteReader());
        }

        dgvMusteriler.DataSource = musteriler;

        object toplam = musteriler.Compute("SUM(borc)", "");
        decimal toplamBorc = toplam == DBNull.Value ? 0 : (decimal)toplam;
        lblToplamBorc.Text = musteriler.Rows.Count + " müşteri  -  Toplam borç: $" + toplamBorc.ToString("N2");
    }

    private void dgvMusteriler_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvMusteriler.Columns.Count == 0) return;

        dgvMusteriler.Columns["musteriNo"].HeaderText = "No";
        dgvMusteriler.Columns["adSoyad"].HeaderText = "Ad Soyad";
        dgvMusteriler.Columns["telefon"].HeaderText = "Telefon";
        dgvMusteriler.Columns["sehir"].HeaderText = "Şehir";
        dgvMusteriler.Columns["borc"].HeaderText = "Borç ($)";

        dgvMusteriler.Columns["musteriNo"].FillWeight = 30;
        dgvMusteriler.Columns["adSoyad"].FillWeight = 150;
        dgvMusteriler.Columns["borc"].FillWeight = 70;
        dgvMusteriler.Columns["borc"].DefaultCellStyle.Format = "N2";
        dgvMusteriler.ClearSelection();
    }

    // Borcu olan müşterinin borç hücresi kırmızı ve kalın gösterilir
    private Font kalinYazi;

    private void dgvMusteriler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvMusteriler.Columns[e.ColumnIndex].Name == "borc" && e.Value is decimal borc && borc > 0)
        {
            if (kalinYazi == null) kalinYazi = new Font(dgvMusteriler.Font, FontStyle.Bold);
            e.CellStyle.ForeColor = Color.DarkRed;
            e.CellStyle.Font = kalinYazi;
        }
    }

    // Müşteri seçilince o müşterinin satışları alttaki tabloda gösterilir
    private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow satir = dgvMusteriler.Rows[e.RowIndex];
        int musteriNo = Convert.ToInt32(satir.Cells["musteriNo"].Value);
        try
        {
            dgvMusteriSatislari.DataSource = Veritabani.SatisListesi(musteriNo);
            grpMusteriSatislari.Text = satir.Cells["adSoyad"].Value + " - satışları (" +
                                       dgvMusteriSatislari.Rows.Count + " satış)";
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    private void dgvMusteriSatislari_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        SatisSekmesi.SatisSutunlariniDuzenle(dgvMusteriSatislari);
        if (dgvMusteriSatislari.Columns.Count > 0)
            dgvMusteriSatislari.Columns["musteri"].Visible = false;   // zaten seçili müşteri
    }

    private void btnAra_Click(object sender, EventArgs e)
    {
        VerileriYukle();
    }

    private void chkBorclu_CheckedChanged(object sender, EventArgs e)
    {
        VerileriYukle();
    }

    private void txtAra_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            VerileriYukle();
        }
    }

    private void HataGoster(Exception hata)
    {
        MessageBox.Show(Veritabani.HataMesaji(hata), "Veritabanı Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
