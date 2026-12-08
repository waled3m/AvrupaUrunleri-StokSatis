namespace AvrupaUrunleriApp;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        tabControlAna = new TabControl();
        tabUrunler = new TabPage();
        tabSatis = new TabPage();
        tabMusteriler = new TabPage();
        tabKarRaporu = new TabPage();
        urunlerSekmesi = new UrunlerSekmesi();
        satisSekmesi = new SatisSekmesi();
        musterilerSekmesi = new MusterilerSekmesi();
        karRaporuSekmesi = new KarRaporuSekmesi();
        statusStripAna = new StatusStrip();
        lblBaglantiDurumu = new ToolStripStatusLabel();
        tabControlAna.SuspendLayout();
        statusStripAna.SuspendLayout();
        SuspendLayout();
        //
        // tabControlAna
        //
        tabControlAna.Controls.Add(tabUrunler);
        tabControlAna.Controls.Add(tabSatis);
        tabControlAna.Controls.Add(tabMusteriler);
        tabControlAna.Controls.Add(tabKarRaporu);
        tabControlAna.Dock = DockStyle.Fill;
        tabControlAna.Location = new Point(0, 0);
        tabControlAna.Name = "tabControlAna";
        tabControlAna.SelectedIndex = 0;
        tabControlAna.Size = new Size(1150, 678);
        tabControlAna.TabIndex = 0;
        tabControlAna.SelectedIndexChanged += tabControlAna_SelectedIndexChanged;
        //
        // tabUrunler
        //
        tabUrunler.Controls.Add(urunlerSekmesi);
        tabUrunler.Location = new Point(4, 24);
        tabUrunler.Name = "tabUrunler";
        tabUrunler.Padding = new Padding(3);
        tabUrunler.Size = new Size(1142, 650);
        tabUrunler.TabIndex = 0;
        tabUrunler.Text = "Ürünler";
        tabUrunler.UseVisualStyleBackColor = true;
        //
        // urunlerSekmesi
        //
        urunlerSekmesi.Dock = DockStyle.Fill;
        urunlerSekmesi.Location = new Point(3, 3);
        urunlerSekmesi.Name = "urunlerSekmesi";
        urunlerSekmesi.Size = new Size(1136, 644);
        urunlerSekmesi.TabIndex = 0;
        //
        // tabSatis
        //
        tabSatis.Controls.Add(satisSekmesi);
        tabSatis.Location = new Point(4, 24);
        tabSatis.Name = "tabSatis";
        tabSatis.Padding = new Padding(3);
        tabSatis.Size = new Size(1142, 650);
        tabSatis.TabIndex = 1;
        tabSatis.Text = "Satış";
        tabSatis.UseVisualStyleBackColor = true;
        //
        // satisSekmesi
        //
        satisSekmesi.Dock = DockStyle.Fill;
        satisSekmesi.Location = new Point(3, 3);
        satisSekmesi.Name = "satisSekmesi";
        satisSekmesi.Size = new Size(1136, 644);
        satisSekmesi.TabIndex = 0;
        //
        // tabMusteriler
        //
        tabMusteriler.Controls.Add(musterilerSekmesi);
        tabMusteriler.Location = new Point(4, 24);
        tabMusteriler.Name = "tabMusteriler";
        tabMusteriler.Padding = new Padding(3);
        tabMusteriler.Size = new Size(1142, 650);
        tabMusteriler.TabIndex = 2;
        tabMusteriler.Text = "Müşteriler";
        tabMusteriler.UseVisualStyleBackColor = true;
        //
        // musterilerSekmesi
        //
        musterilerSekmesi.Dock = DockStyle.Fill;
        musterilerSekmesi.Location = new Point(3, 3);
        musterilerSekmesi.Name = "musterilerSekmesi";
        musterilerSekmesi.Size = new Size(1136, 644);
        musterilerSekmesi.TabIndex = 0;
        //
        // tabKarRaporu
        //
        tabKarRaporu.Controls.Add(karRaporuSekmesi);
        tabKarRaporu.Location = new Point(4, 24);
        tabKarRaporu.Name = "tabKarRaporu";
        tabKarRaporu.Padding = new Padding(3);
        tabKarRaporu.Size = new Size(1142, 650);
        tabKarRaporu.TabIndex = 3;
        tabKarRaporu.Text = "Kâr Raporu";
        tabKarRaporu.UseVisualStyleBackColor = true;
        //
        // karRaporuSekmesi
        //
        karRaporuSekmesi.Dock = DockStyle.Fill;
        karRaporuSekmesi.Location = new Point(3, 3);
        karRaporuSekmesi.Name = "karRaporuSekmesi";
        karRaporuSekmesi.Size = new Size(1136, 644);
        karRaporuSekmesi.TabIndex = 0;
        //
        // statusStripAna
        //
        statusStripAna.ImageScalingSize = new Size(20, 20);
        statusStripAna.Items.AddRange(new ToolStripItem[] { lblBaglantiDurumu });
        statusStripAna.Location = new Point(0, 678);
        statusStripAna.Name = "statusStripAna";
        statusStripAna.Size = new Size(1150, 22);
        statusStripAna.TabIndex = 1;
        //
        // lblBaglantiDurumu
        //
        lblBaglantiDurumu.Name = "lblBaglantiDurumu";
        lblBaglantiDurumu.Size = new Size(190, 20);
        lblBaglantiDurumu.Text = "Bağlantı kontrol ediliyor...";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 700);
        MinimumSize = new Size(1000, 600);
        Controls.Add(tabControlAna);
        Controls.Add(statusStripAna);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Avrupa Ürünleri Stok ve Satış Yönetim Sistemi";
        Load += AnaForm_Load;
        tabControlAna.ResumeLayout(false);
        statusStripAna.ResumeLayout(false);
        statusStripAna.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TabControl tabControlAna;
    private TabPage tabUrunler;
    private TabPage tabSatis;
    private TabPage tabMusteriler;
    private TabPage tabKarRaporu;
    private UrunlerSekmesi urunlerSekmesi;
    private SatisSekmesi satisSekmesi;
    private MusterilerSekmesi musterilerSekmesi;
    private KarRaporuSekmesi karRaporuSekmesi;
    private StatusStrip statusStripAna;
    private ToolStripStatusLabel lblBaglantiDurumu;
}
