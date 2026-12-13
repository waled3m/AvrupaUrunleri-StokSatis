namespace AvrupaUrunleriApp;

// Ana pencere: 4 sekme (Ürünler, Satış, Müşteriler, Kâr Raporu)
public partial class AnaForm : Form
{
    public AnaForm()
    {
        InitializeComponent();
    }

    // Pencere açılırken veritabanı bağlantısı kontrol edilir
    private void AnaForm_Load(object sender, EventArgs e)
    {
        try
        {
            long urunSayisi = Veritabani.BaglantiyiTestEt();
            lblBaglantiDurumu.Text = "Veritabanına bağlanıldı (AvrupaUrunleri) - Toplam ürün: " + urunSayisi;
        }
        catch (Exception hata)
        {
            lblBaglantiDurumu.Text = "Veritabanına bağlanılamadı!";
            lblBaglantiDurumu.ForeColor = Color.Red;
            MessageBox.Show("Veritabanına bağlanılamadı:\n" + hata.Message, "Bağlantı Hatası",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Bağlantı başarılı: sekmelerin verileri yüklenir
        urunlerSekmesi.VerileriYukle();
        satisSekmesi.VerileriYukle();
        musterilerSekmesi.VerileriYukle();
        karRaporuSekmesi.VerileriYukle();
    }

    // Sekme değiştirilince o sekmenin verileri yenilenir; böylece bir sekmede
    // yapılan değişiklik (ör. satıştan sonra azalan stok) diğerinde de görünür.
    private void tabControlAna_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tabControlAna.SelectedTab == tabUrunler)
            urunlerSekmesi.ListeyiYenile();
        else if (tabControlAna.SelectedTab == tabSatis)
            satisSekmesi.VerileriYukle();
        else if (tabControlAna.SelectedTab == tabMusteriler)
            musterilerSekmesi.VerileriYukle();
        else if (tabControlAna.SelectedTab == tabKarRaporu)
            karRaporuSekmesi.VerileriYukle();
    }
}
