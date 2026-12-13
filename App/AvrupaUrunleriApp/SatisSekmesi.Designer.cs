namespace AvrupaUrunleriApp;

partial class SatisSekmesi
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlSol = new Panel();
        grpYeniSatis = new GroupBox();
        lblMusteri = new Label();
        cmbMusteri = new ComboBox();
        lblUrun = new Label();
        cmbUrun = new ComboBox();
        lblUrunBilgi = new Label();
        lblAdet = new Label();
        nudAdet = new NumericUpDown();
        lblTutar = new Label();
        lblTutarDeger = new Label();
        lblOdenen = new Label();
        nudOdenen = new NumericUpDown();
        lblOdemeTuru = new Label();
        cmbOdemeTuru = new ComboBox();
        lblKalan = new Label();
        btnSatisYap = new Button();
        lblAciklama = new Label();
        grpSonSatislar = new GroupBox();
        dgvSatislar = new DataGridView();
        pnlSol.SuspendLayout();
        grpYeniSatis.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudAdet).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudOdenen).BeginInit();
        grpSonSatislar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSatislar).BeginInit();
        SuspendLayout();
        //
        // pnlSol
        //
        pnlSol.Controls.Add(grpYeniSatis);
        pnlSol.Controls.Add(lblAciklama);
        pnlSol.Dock = DockStyle.Left;
        pnlSol.Location = new Point(0, 0);
        pnlSol.Name = "pnlSol";
        pnlSol.Size = new Size(460, 620);
        pnlSol.TabIndex = 0;
        //
        // grpYeniSatis
        //
        grpYeniSatis.Controls.Add(lblMusteri);
        grpYeniSatis.Controls.Add(cmbMusteri);
        grpYeniSatis.Controls.Add(lblUrun);
        grpYeniSatis.Controls.Add(cmbUrun);
        grpYeniSatis.Controls.Add(lblUrunBilgi);
        grpYeniSatis.Controls.Add(lblAdet);
        grpYeniSatis.Controls.Add(nudAdet);
        grpYeniSatis.Controls.Add(lblTutar);
        grpYeniSatis.Controls.Add(lblTutarDeger);
        grpYeniSatis.Controls.Add(lblOdenen);
        grpYeniSatis.Controls.Add(nudOdenen);
        grpYeniSatis.Controls.Add(lblOdemeTuru);
        grpYeniSatis.Controls.Add(cmbOdemeTuru);
        grpYeniSatis.Controls.Add(lblKalan);
        grpYeniSatis.Controls.Add(btnSatisYap);
        grpYeniSatis.Location = new Point(10, 6);
        grpYeniSatis.Name = "grpYeniSatis";
        grpYeniSatis.Size = new Size(440, 345);
        grpYeniSatis.TabIndex = 0;
        grpYeniSatis.TabStop = false;
        grpYeniSatis.Text = "Yeni Satış";
        //
        // lblMusteri
        //
        lblMusteri.AutoSize = true;
        lblMusteri.Location = new Point(14, 33);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Text = "Müşteri:";
        //
        // cmbMusteri
        //
        cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMusteri.Location = new Point(130, 30);
        cmbMusteri.Name = "cmbMusteri";
        cmbMusteri.Size = new Size(295, 23);
        cmbMusteri.TabIndex = 0;
        //
        // lblUrun
        //
        lblUrun.AutoSize = true;
        lblUrun.Location = new Point(14, 67);
        lblUrun.Name = "lblUrun";
        lblUrun.Text = "Ürün:";
        //
        // cmbUrun
        //
        cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUrun.Location = new Point(130, 64);
        cmbUrun.Name = "cmbUrun";
        cmbUrun.Size = new Size(295, 23);
        cmbUrun.TabIndex = 1;
        cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged;
        //
        // lblUrunBilgi
        //
        lblUrunBilgi.AutoSize = true;
        lblUrunBilgi.ForeColor = SystemColors.GrayText;
        lblUrunBilgi.Location = new Point(130, 93);
        lblUrunBilgi.Name = "lblUrunBilgi";
        lblUrunBilgi.Text = "";
        //
        // lblAdet
        //
        lblAdet.AutoSize = true;
        lblAdet.Location = new Point(14, 125);
        lblAdet.Name = "lblAdet";
        lblAdet.Text = "Adet:";
        //
        // nudAdet
        //
        nudAdet.Location = new Point(130, 122);
        nudAdet.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudAdet.Name = "nudAdet";
        nudAdet.Size = new Size(80, 23);
        nudAdet.TabIndex = 2;
        nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
        nudAdet.ValueChanged += nudAdet_ValueChanged;
        //
        // lblTutar
        //
        lblTutar.AutoSize = true;
        lblTutar.Location = new Point(14, 159);
        lblTutar.Name = "lblTutar";
        lblTutar.Text = "Tutar ($):";
        //
        // lblTutarDeger
        //
        lblTutarDeger.AutoSize = true;
        lblTutarDeger.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTutarDeger.Location = new Point(128, 156);
        lblTutarDeger.Name = "lblTutarDeger";
        lblTutarDeger.Text = "0.00";
        //
        // lblOdenen
        //
        lblOdenen.AutoSize = true;
        lblOdenen.Location = new Point(14, 193);
        lblOdenen.Name = "lblOdenen";
        lblOdenen.Text = "Ödenen ($):";
        //
        // nudOdenen
        //
        nudOdenen.DecimalPlaces = 2;
        nudOdenen.Location = new Point(130, 190);
        nudOdenen.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudOdenen.Name = "nudOdenen";
        nudOdenen.Size = new Size(120, 23);
        nudOdenen.TabIndex = 3;
        nudOdenen.ThousandsSeparator = true;
        nudOdenen.ValueChanged += nudOdenen_ValueChanged;
        //
        // lblOdemeTuru
        //
        lblOdemeTuru.AutoSize = true;
        lblOdemeTuru.Location = new Point(14, 227);
        lblOdemeTuru.Name = "lblOdemeTuru";
        lblOdemeTuru.Text = "Ödeme Türü:";
        //
        // cmbOdemeTuru
        //
        cmbOdemeTuru.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kart", "Havale" });
        cmbOdemeTuru.Location = new Point(130, 224);
        cmbOdemeTuru.Name = "cmbOdemeTuru";
        cmbOdemeTuru.Size = new Size(120, 23);
        cmbOdemeTuru.TabIndex = 4;
        //
        // lblKalan
        //
        lblKalan.Location = new Point(130, 254);
        lblKalan.Name = "lblKalan";
        lblKalan.Size = new Size(300, 34);
        lblKalan.Text = "";
        //
        // btnSatisYap
        //
        btnSatisYap.Location = new Point(130, 292);
        btnSatisYap.Name = "btnSatisYap";
        btnSatisYap.Size = new Size(170, 36);
        btnSatisYap.TabIndex = 5;
        btnSatisYap.Text = "Satışı Yap";
        btnSatisYap.UseVisualStyleBackColor = true;
        btnSatisYap.Click += btnSatisYap_Click;
        //
        // lblAciklama
        //
        lblAciklama.ForeColor = SystemColors.GrayText;
        lblAciklama.Location = new Point(14, 362);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(430, 110);
        lblAciklama.Text = "Satış, \"satisYap\" saklı yordamı (CALL) ile yapılır.\r\n\r\n" +
            "Stok kontrolü, stoktan düşme, satış toplamının hesaplanması ve garanti kaydının " +
            "oluşturulması veritabanındaki tetikleyiciler tarafından yapılır.\r\n\r\n" +
            "Ödenen tutar satış tutarından az ise kalan tutar müşterinin borcu olur (yalnızca kayıtlı müşteri).";
        //
        // grpSonSatislar
        //
        grpSonSatislar.Controls.Add(dgvSatislar);
        grpSonSatislar.Dock = DockStyle.Fill;
        grpSonSatislar.Location = new Point(460, 0);
        grpSonSatislar.Name = "grpSonSatislar";
        grpSonSatislar.Padding = new Padding(6);
        grpSonSatislar.Size = new Size(680, 620);
        grpSonSatislar.TabIndex = 1;
        grpSonSatislar.TabStop = false;
        grpSonSatislar.Text = "Satışlar (en yeni üstte)";
        //
        // dgvSatislar
        //
        dgvSatislar.AllowUserToAddRows = false;
        dgvSatislar.AllowUserToDeleteRows = false;
        dgvSatislar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSatislar.BackgroundColor = SystemColors.Window;
        dgvSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSatislar.Dock = DockStyle.Fill;
        dgvSatislar.Location = new Point(6, 22);
        dgvSatislar.MultiSelect = false;
        dgvSatislar.Name = "dgvSatislar";
        dgvSatislar.ReadOnly = true;
        dgvSatislar.RowHeadersVisible = false;
        dgvSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSatislar.Size = new Size(668, 592);
        dgvSatislar.TabIndex = 0;
        dgvSatislar.DataBindingComplete += dgvSatislar_DataBindingComplete;
        //
        // SatisSekmesi
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(grpSonSatislar);
        Controls.Add(pnlSol);
        Name = "SatisSekmesi";
        Size = new Size(1140, 620);
        pnlSol.ResumeLayout(false);
        grpYeniSatis.ResumeLayout(false);
        grpYeniSatis.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudAdet).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudOdenen).EndInit();
        grpSonSatislar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSatislar).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlSol;
    private GroupBox grpYeniSatis;
    private Label lblMusteri;
    private ComboBox cmbMusteri;
    private Label lblUrun;
    private ComboBox cmbUrun;
    private Label lblUrunBilgi;
    private Label lblAdet;
    private NumericUpDown nudAdet;
    private Label lblTutar;
    private Label lblTutarDeger;
    private Label lblOdenen;
    private NumericUpDown nudOdenen;
    private Label lblOdemeTuru;
    private ComboBox cmbOdemeTuru;
    private Label lblKalan;
    private Button btnSatisYap;
    private Label lblAciklama;
    private GroupBox grpSonSatislar;
    private DataGridView dgvSatislar;
}
