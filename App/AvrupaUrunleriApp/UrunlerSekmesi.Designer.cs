namespace AvrupaUrunleriApp;

partial class UrunlerSekmesi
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
        dgvUrunler = new DataGridView();
        pnlArama = new Panel();
        lblAra = new Label();
        txtAra = new TextBox();
        lblAraKategori = new Label();
        cmbAraKategori = new ComboBox();
        btnAra = new Button();
        btnTumunuGoster = new Button();
        lblSonuc = new Label();
        pnlDetay = new Panel();
        grpUrunBilgileri = new GroupBox();
        lblBarkod = new Label();
        txtBarkod = new TextBox();
        lblAdi = new Label();
        txtAdi = new TextBox();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        lblMarka = new Label();
        cmbMarka = new ComboBox();
        lblFiyat = new Label();
        nudFiyat = new NumericUpDown();
        lblGaranti = new Label();
        nudGaranti = new NumericUpDown();
        lblTip = new Label();
        cmbTip = new ComboBox();
        grpAltTip = new GroupBox();
        pnlSes = new Panel();
        lblBluetooth = new Label();
        txtBluetooth = new TextBox();
        lblPil = new Label();
        txtPil = new TextBox();
        chkGurultu = new CheckBox();
        pnlEv = new Panel();
        lblWatt = new Label();
        txtWatt = new TextBox();
        lblVoltaj = new Label();
        txtVoltaj = new TextBox();
        lblFis = new Label();
        cmbFis = new ComboBox();
        pnlBilgisayar = new Panel();
        lblBaglanti = new Label();
        cmbBaglanti = new ComboBox();
        lblKlavye = new Label();
        txtKlavye = new TextBox();
        lblAltTipYok = new Label();
        btnYeni = new Button();
        btnEkle = new Button();
        btnGuncelle = new Button();
        btnSil = new Button();
        grpFiyatGecmisi = new GroupBox();
        dgvFiyatGecmisi = new DataGridView();
        pnlSol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
        pnlArama.SuspendLayout();
        pnlDetay.SuspendLayout();
        grpUrunBilgileri.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudGaranti).BeginInit();
        grpAltTip.SuspendLayout();
        pnlSes.SuspendLayout();
        pnlEv.SuspendLayout();
        pnlBilgisayar.SuspendLayout();
        grpFiyatGecmisi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFiyatGecmisi).BeginInit();
        SuspendLayout();
        //
        // pnlSol
        //
        pnlSol.Controls.Add(dgvUrunler);
        pnlSol.Controls.Add(pnlArama);
        pnlSol.Dock = DockStyle.Fill;
        pnlSol.Location = new Point(0, 0);
        pnlSol.Name = "pnlSol";
        pnlSol.Padding = new Padding(6, 0, 0, 6);
        pnlSol.Size = new Size(694, 620);
        pnlSol.TabIndex = 0;
        //
        // dgvUrunler
        //
        dgvUrunler.AllowUserToAddRows = false;
        dgvUrunler.AllowUserToDeleteRows = false;
        dgvUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUrunler.BackgroundColor = SystemColors.Window;
        dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUrunler.Dock = DockStyle.Fill;
        dgvUrunler.Location = new Point(6, 44);
        dgvUrunler.MultiSelect = false;
        dgvUrunler.Name = "dgvUrunler";
        dgvUrunler.ReadOnly = true;
        dgvUrunler.RowHeadersVisible = false;
        dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUrunler.Size = new Size(688, 570);
        dgvUrunler.TabIndex = 1;
        dgvUrunler.CellClick += dgvUrunler_CellClick;
        dgvUrunler.DataBindingComplete += dgvUrunler_DataBindingComplete;
        //
        // pnlArama
        //
        pnlArama.Controls.Add(lblAra);
        pnlArama.Controls.Add(txtAra);
        pnlArama.Controls.Add(lblAraKategori);
        pnlArama.Controls.Add(cmbAraKategori);
        pnlArama.Controls.Add(btnAra);
        pnlArama.Controls.Add(btnTumunuGoster);
        pnlArama.Controls.Add(lblSonuc);
        pnlArama.Dock = DockStyle.Top;
        pnlArama.Location = new Point(6, 0);
        pnlArama.Name = "pnlArama";
        pnlArama.Size = new Size(688, 44);
        pnlArama.TabIndex = 0;
        //
        // lblAra
        //
        lblAra.AutoSize = true;
        lblAra.Location = new Point(0, 14);
        lblAra.Name = "lblAra";
        lblAra.Text = "Ara:";
        //
        // txtAra
        //
        txtAra.Location = new Point(34, 11);
        txtAra.Name = "txtAra";
        txtAra.PlaceholderText = "Ürün adı, marka veya barkod";
        txtAra.Size = new Size(210, 23);
        txtAra.TabIndex = 0;
        txtAra.KeyDown += txtAra_KeyDown;
        //
        // lblAraKategori
        //
        lblAraKategori.AutoSize = true;
        lblAraKategori.Location = new Point(254, 14);
        lblAraKategori.Name = "lblAraKategori";
        lblAraKategori.Text = "Kategori:";
        //
        // cmbAraKategori
        //
        cmbAraKategori.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAraKategori.Location = new Point(314, 11);
        cmbAraKategori.Name = "cmbAraKategori";
        cmbAraKategori.Size = new Size(170, 23);
        cmbAraKategori.TabIndex = 1;
        //
        // btnAra
        //
        btnAra.Location = new Point(492, 10);
        btnAra.Name = "btnAra";
        btnAra.Size = new Size(60, 26);
        btnAra.TabIndex = 2;
        btnAra.Text = "Ara";
        btnAra.UseVisualStyleBackColor = true;
        btnAra.Click += btnAra_Click;
        //
        // btnTumunuGoster
        //
        btnTumunuGoster.Location = new Point(558, 10);
        btnTumunuGoster.Name = "btnTumunuGoster";
        btnTumunuGoster.Size = new Size(105, 26);
        btnTumunuGoster.TabIndex = 3;
        btnTumunuGoster.Text = "Tümünü Göster";
        btnTumunuGoster.UseVisualStyleBackColor = true;
        btnTumunuGoster.Click += btnTumunuGoster_Click;
        //
        // lblSonuc
        //
        lblSonuc.AutoSize = true;
        lblSonuc.ForeColor = SystemColors.GrayText;
        lblSonuc.Location = new Point(670, 14);
        lblSonuc.Name = "lblSonuc";
        lblSonuc.Text = "";
        //
        // pnlDetay
        //
        pnlDetay.AutoScroll = true;
        pnlDetay.Controls.Add(grpUrunBilgileri);
        pnlDetay.Controls.Add(grpAltTip);
        pnlDetay.Controls.Add(btnYeni);
        pnlDetay.Controls.Add(btnEkle);
        pnlDetay.Controls.Add(btnGuncelle);
        pnlDetay.Controls.Add(btnSil);
        pnlDetay.Controls.Add(grpFiyatGecmisi);
        pnlDetay.Dock = DockStyle.Right;
        pnlDetay.Location = new Point(694, 0);
        pnlDetay.Name = "pnlDetay";
        pnlDetay.Size = new Size(446, 620);
        pnlDetay.TabIndex = 1;
        //
        // grpUrunBilgileri
        //
        grpUrunBilgileri.Controls.Add(lblBarkod);
        grpUrunBilgileri.Controls.Add(txtBarkod);
        grpUrunBilgileri.Controls.Add(lblAdi);
        grpUrunBilgileri.Controls.Add(txtAdi);
        grpUrunBilgileri.Controls.Add(lblKategori);
        grpUrunBilgileri.Controls.Add(cmbKategori);
        grpUrunBilgileri.Controls.Add(lblMarka);
        grpUrunBilgileri.Controls.Add(cmbMarka);
        grpUrunBilgileri.Controls.Add(lblFiyat);
        grpUrunBilgileri.Controls.Add(nudFiyat);
        grpUrunBilgileri.Controls.Add(lblGaranti);
        grpUrunBilgileri.Controls.Add(nudGaranti);
        grpUrunBilgileri.Controls.Add(lblTip);
        grpUrunBilgileri.Controls.Add(cmbTip);
        grpUrunBilgileri.Location = new Point(10, 6);
        grpUrunBilgileri.Name = "grpUrunBilgileri";
        grpUrunBilgileri.Size = new Size(424, 255);
        grpUrunBilgileri.TabIndex = 0;
        grpUrunBilgileri.TabStop = false;
        grpUrunBilgileri.Text = "Yeni Ürün";
        //
        // lblBarkod
        //
        lblBarkod.AutoSize = true;
        lblBarkod.Location = new Point(12, 29);
        lblBarkod.Name = "lblBarkod";
        lblBarkod.Text = "Barkod:";
        //
        // txtBarkod
        //
        txtBarkod.Location = new Point(135, 26);
        txtBarkod.MaxLength = 13;
        txtBarkod.Name = "txtBarkod";
        txtBarkod.Size = new Size(275, 23);
        txtBarkod.TabIndex = 0;
        //
        // lblAdi
        //
        lblAdi.AutoSize = true;
        lblAdi.Location = new Point(12, 61);
        lblAdi.Name = "lblAdi";
        lblAdi.Text = "Ürün Adı:";
        //
        // txtAdi
        //
        txtAdi.Location = new Point(135, 58);
        txtAdi.MaxLength = 100;
        txtAdi.Name = "txtAdi";
        txtAdi.Size = new Size(275, 23);
        txtAdi.TabIndex = 1;
        //
        // lblKategori
        //
        lblKategori.AutoSize = true;
        lblKategori.Location = new Point(12, 93);
        lblKategori.Name = "lblKategori";
        lblKategori.Text = "Kategori:";
        //
        // cmbKategori
        //
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategori.Location = new Point(135, 90);
        cmbKategori.Name = "cmbKategori";
        cmbKategori.Size = new Size(275, 23);
        cmbKategori.TabIndex = 2;
        //
        // lblMarka
        //
        lblMarka.AutoSize = true;
        lblMarka.Location = new Point(12, 125);
        lblMarka.Name = "lblMarka";
        lblMarka.Text = "Marka:";
        //
        // cmbMarka
        //
        cmbMarka.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMarka.Location = new Point(135, 122);
        cmbMarka.Name = "cmbMarka";
        cmbMarka.Size = new Size(275, 23);
        cmbMarka.TabIndex = 3;
        //
        // lblFiyat
        //
        lblFiyat.AutoSize = true;
        lblFiyat.Location = new Point(12, 157);
        lblFiyat.Name = "lblFiyat";
        lblFiyat.Text = "Satış Fiyatı ($):";
        //
        // nudFiyat
        //
        nudFiyat.DecimalPlaces = 2;
        nudFiyat.Location = new Point(135, 154);
        nudFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudFiyat.Name = "nudFiyat";
        nudFiyat.Size = new Size(120, 23);
        nudFiyat.TabIndex = 4;
        nudFiyat.ThousandsSeparator = true;
        //
        // lblGaranti
        //
        lblGaranti.AutoSize = true;
        lblGaranti.Location = new Point(12, 189);
        lblGaranti.Name = "lblGaranti";
        lblGaranti.Text = "Garanti (ay):";
        //
        // nudGaranti
        //
        nudGaranti.Location = new Point(135, 186);
        nudGaranti.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        nudGaranti.Name = "nudGaranti";
        nudGaranti.Size = new Size(120, 23);
        nudGaranti.TabIndex = 5;
        //
        // lblTip
        //
        lblTip.AutoSize = true;
        lblTip.Location = new Point(12, 221);
        lblTip.Name = "lblTip";
        lblTip.Text = "Ürün Tipi:";
        //
        // cmbTip
        //
        cmbTip.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTip.Items.AddRange(new object[] { "S - Ses Cihazı", "E - Küçük Ev Aleti", "B - Bilgisayar Aksesuarı", "D - Diğer" });
        cmbTip.Location = new Point(135, 218);
        cmbTip.Name = "cmbTip";
        cmbTip.Size = new Size(275, 23);
        cmbTip.TabIndex = 6;
        cmbTip.SelectedIndexChanged += cmbTip_SelectedIndexChanged;
        //
        // grpAltTip
        //
        grpAltTip.Controls.Add(pnlSes);
        grpAltTip.Controls.Add(pnlEv);
        grpAltTip.Controls.Add(pnlBilgisayar);
        grpAltTip.Controls.Add(lblAltTipYok);
        grpAltTip.Location = new Point(10, 267);
        grpAltTip.Name = "grpAltTip";
        grpAltTip.Size = new Size(424, 122);
        grpAltTip.TabIndex = 1;
        grpAltTip.TabStop = false;
        grpAltTip.Text = "Alt Tip Bilgileri";
        //
        // pnlSes
        //
        pnlSes.Controls.Add(lblBluetooth);
        pnlSes.Controls.Add(txtBluetooth);
        pnlSes.Controls.Add(lblPil);
        pnlSes.Controls.Add(txtPil);
        pnlSes.Controls.Add(chkGurultu);
        pnlSes.Location = new Point(3, 19);
        pnlSes.Name = "pnlSes";
        pnlSes.Size = new Size(418, 98);
        pnlSes.TabIndex = 0;
        pnlSes.Visible = false;
        //
        // lblBluetooth
        //
        lblBluetooth.AutoSize = true;
        lblBluetooth.Location = new Point(9, 7);
        lblBluetooth.Name = "lblBluetooth";
        lblBluetooth.Text = "Bluetooth Sürümü:";
        //
        // txtBluetooth
        //
        txtBluetooth.Location = new Point(132, 4);
        txtBluetooth.MaxLength = 10;
        txtBluetooth.Name = "txtBluetooth";
        txtBluetooth.Size = new Size(120, 23);
        txtBluetooth.TabIndex = 0;
        //
        // lblPil
        //
        lblPil.AutoSize = true;
        lblPil.Location = new Point(9, 39);
        lblPil.Name = "lblPil";
        lblPil.Text = "Pil Ömrü (saat):";
        //
        // txtPil
        //
        txtPil.Location = new Point(132, 36);
        txtPil.Name = "txtPil";
        txtPil.Size = new Size(120, 23);
        txtPil.TabIndex = 1;
        //
        // chkGurultu
        //
        chkGurultu.AutoSize = true;
        chkGurultu.Location = new Point(132, 69);
        chkGurultu.Name = "chkGurultu";
        chkGurultu.TabIndex = 2;
        chkGurultu.Text = "Gürültü engelleme var";
        chkGurultu.UseVisualStyleBackColor = true;
        //
        // pnlEv
        //
        pnlEv.Controls.Add(lblWatt);
        pnlEv.Controls.Add(txtWatt);
        pnlEv.Controls.Add(lblVoltaj);
        pnlEv.Controls.Add(txtVoltaj);
        pnlEv.Controls.Add(lblFis);
        pnlEv.Controls.Add(cmbFis);
        pnlEv.Location = new Point(3, 19);
        pnlEv.Name = "pnlEv";
        pnlEv.Size = new Size(418, 98);
        pnlEv.TabIndex = 1;
        pnlEv.Visible = false;
        //
        // lblWatt
        //
        lblWatt.AutoSize = true;
        lblWatt.Location = new Point(9, 7);
        lblWatt.Name = "lblWatt";
        lblWatt.Text = "Güç (watt):";
        //
        // txtWatt
        //
        txtWatt.Location = new Point(132, 4);
        txtWatt.Name = "txtWatt";
        txtWatt.Size = new Size(120, 23);
        txtWatt.TabIndex = 0;
        //
        // lblVoltaj
        //
        lblVoltaj.AutoSize = true;
        lblVoltaj.Location = new Point(9, 39);
        lblVoltaj.Name = "lblVoltaj";
        lblVoltaj.Text = "Voltaj:";
        //
        // txtVoltaj
        //
        txtVoltaj.Location = new Point(132, 36);
        txtVoltaj.MaxLength = 20;
        txtVoltaj.Name = "txtVoltaj";
        txtVoltaj.Size = new Size(120, 23);
        txtVoltaj.TabIndex = 1;
        txtVoltaj.Text = "220-240V";
        //
        // lblFis
        //
        lblFis.AutoSize = true;
        lblFis.Location = new Point(9, 71);
        lblFis.Name = "lblFis";
        lblFis.Text = "Fiş Tipi:";
        //
        // cmbFis
        //
        cmbFis.Items.AddRange(new object[] { "Tip F (Schuko)", "Tip G (İngiliz)", "Tip C (Avrupa)" });
        cmbFis.Location = new Point(132, 68);
        cmbFis.MaxLength = 30;
        cmbFis.Name = "cmbFis";
        cmbFis.Size = new Size(275, 23);
        cmbFis.TabIndex = 2;
        //
        // pnlBilgisayar
        //
        pnlBilgisayar.Controls.Add(lblBaglanti);
        pnlBilgisayar.Controls.Add(cmbBaglanti);
        pnlBilgisayar.Controls.Add(lblKlavye);
        pnlBilgisayar.Controls.Add(txtKlavye);
        pnlBilgisayar.Location = new Point(3, 19);
        pnlBilgisayar.Name = "pnlBilgisayar";
        pnlBilgisayar.Size = new Size(418, 98);
        pnlBilgisayar.TabIndex = 2;
        pnlBilgisayar.Visible = false;
        //
        // lblBaglanti
        //
        lblBaglanti.AutoSize = true;
        lblBaglanti.Location = new Point(9, 7);
        lblBaglanti.Name = "lblBaglanti";
        lblBaglanti.Text = "Bağlantı Tipi:";
        //
        // cmbBaglanti
        //
        cmbBaglanti.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBaglanti.Items.AddRange(new object[] { "Kablolu", "Bluetooth", "2.4 GHz" });
        cmbBaglanti.Location = new Point(132, 4);
        cmbBaglanti.Name = "cmbBaglanti";
        cmbBaglanti.Size = new Size(150, 23);
        cmbBaglanti.TabIndex = 0;
        //
        // lblKlavye
        //
        lblKlavye.AutoSize = true;
        lblKlavye.Location = new Point(9, 39);
        lblKlavye.Name = "lblKlavye";
        lblKlavye.Text = "Klavye Düzeni:";
        //
        // txtKlavye
        //
        txtKlavye.Location = new Point(132, 36);
        txtKlavye.MaxLength = 30;
        txtKlavye.Name = "txtKlavye";
        txtKlavye.PlaceholderText = "Fare ise boş bırakın";
        txtKlavye.Size = new Size(275, 23);
        txtKlavye.TabIndex = 1;
        //
        // lblAltTipYok
        //
        lblAltTipYok.ForeColor = SystemColors.GrayText;
        lblAltTipYok.Location = new Point(12, 30);
        lblAltTipYok.Name = "lblAltTipYok";
        lblAltTipYok.Size = new Size(400, 60);
        lblAltTipYok.Text = "Önce ürün tipini seçiniz.";
        //
        // btnYeni
        //
        btnYeni.Location = new Point(10, 397);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(100, 32);
        btnYeni.TabIndex = 2;
        btnYeni.Text = "Yeni / Temizle";
        btnYeni.UseVisualStyleBackColor = true;
        btnYeni.Click += btnYeni_Click;
        //
        // btnEkle
        //
        btnEkle.Location = new Point(118, 397);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(100, 32);
        btnEkle.TabIndex = 3;
        btnEkle.Text = "Ekle";
        btnEkle.UseVisualStyleBackColor = true;
        btnEkle.Click += btnEkle_Click;
        //
        // btnGuncelle
        //
        btnGuncelle.Location = new Point(226, 397);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new Size(100, 32);
        btnGuncelle.TabIndex = 4;
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.UseVisualStyleBackColor = true;
        btnGuncelle.Click += btnGuncelle_Click;
        //
        // btnSil
        //
        btnSil.ForeColor = Color.DarkRed;
        btnSil.Location = new Point(334, 397);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(100, 32);
        btnSil.TabIndex = 5;
        btnSil.Text = "Sil";
        btnSil.UseVisualStyleBackColor = true;
        btnSil.Click += btnSil_Click;
        //
        // grpFiyatGecmisi
        //
        grpFiyatGecmisi.Controls.Add(dgvFiyatGecmisi);
        grpFiyatGecmisi.Location = new Point(10, 437);
        grpFiyatGecmisi.Name = "grpFiyatGecmisi";
        grpFiyatGecmisi.Size = new Size(424, 170);
        grpFiyatGecmisi.TabIndex = 6;
        grpFiyatGecmisi.TabStop = false;
        grpFiyatGecmisi.Text = "Fiyat Geçmişi (tetikleyici ile tutulur)";
        //
        // dgvFiyatGecmisi
        //
        dgvFiyatGecmisi.AllowUserToAddRows = false;
        dgvFiyatGecmisi.AllowUserToDeleteRows = false;
        dgvFiyatGecmisi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvFiyatGecmisi.BackgroundColor = SystemColors.Window;
        dgvFiyatGecmisi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvFiyatGecmisi.Dock = DockStyle.Fill;
        dgvFiyatGecmisi.Location = new Point(3, 19);
        dgvFiyatGecmisi.Name = "dgvFiyatGecmisi";
        dgvFiyatGecmisi.ReadOnly = true;
        dgvFiyatGecmisi.RowHeadersVisible = false;
        dgvFiyatGecmisi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFiyatGecmisi.Size = new Size(418, 148);
        dgvFiyatGecmisi.TabIndex = 0;
        dgvFiyatGecmisi.DataBindingComplete += dgvFiyatGecmisi_DataBindingComplete;
        //
        // UrunlerSekmesi
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSol);
        Controls.Add(pnlDetay);
        Name = "UrunlerSekmesi";
        Size = new Size(1140, 620);
        pnlSol.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
        pnlArama.ResumeLayout(false);
        pnlArama.PerformLayout();
        pnlDetay.ResumeLayout(false);
        grpUrunBilgileri.ResumeLayout(false);
        grpUrunBilgileri.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudGaranti).EndInit();
        grpAltTip.ResumeLayout(false);
        pnlSes.ResumeLayout(false);
        pnlSes.PerformLayout();
        pnlEv.ResumeLayout(false);
        pnlEv.PerformLayout();
        pnlBilgisayar.ResumeLayout(false);
        pnlBilgisayar.PerformLayout();
        grpFiyatGecmisi.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvFiyatGecmisi).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlSol;
    private DataGridView dgvUrunler;
    private Panel pnlArama;
    private Label lblAra;
    private TextBox txtAra;
    private Label lblAraKategori;
    private ComboBox cmbAraKategori;
    private Button btnAra;
    private Button btnTumunuGoster;
    private Label lblSonuc;
    private Panel pnlDetay;
    private GroupBox grpUrunBilgileri;
    private Label lblBarkod;
    private TextBox txtBarkod;
    private Label lblAdi;
    private TextBox txtAdi;
    private Label lblKategori;
    private ComboBox cmbKategori;
    private Label lblMarka;
    private ComboBox cmbMarka;
    private Label lblFiyat;
    private NumericUpDown nudFiyat;
    private Label lblGaranti;
    private NumericUpDown nudGaranti;
    private Label lblTip;
    private ComboBox cmbTip;
    private GroupBox grpAltTip;
    private Panel pnlSes;
    private Label lblBluetooth;
    private TextBox txtBluetooth;
    private Label lblPil;
    private TextBox txtPil;
    private CheckBox chkGurultu;
    private Panel pnlEv;
    private Label lblWatt;
    private TextBox txtWatt;
    private Label lblVoltaj;
    private TextBox txtVoltaj;
    private Label lblFis;
    private ComboBox cmbFis;
    private Panel pnlBilgisayar;
    private Label lblBaglanti;
    private ComboBox cmbBaglanti;
    private Label lblKlavye;
    private TextBox txtKlavye;
    private Label lblAltTipYok;
    private Button btnYeni;
    private Button btnEkle;
    private Button btnGuncelle;
    private Button btnSil;
    private GroupBox grpFiyatGecmisi;
    private DataGridView dgvFiyatGecmisi;
}
