namespace AvrupaUrunleriApp;

partial class MusterilerSekmesi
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
        pnlUst = new Panel();
        lblAra = new Label();
        txtAra = new TextBox();
        chkBorclu = new CheckBox();
        btnAra = new Button();
        lblToplamBorc = new Label();
        grpMusteriler = new GroupBox();
        dgvMusteriler = new DataGridView();
        grpMusteriSatislari = new GroupBox();
        dgvMusteriSatislari = new DataGridView();
        pnlUst.SuspendLayout();
        grpMusteriler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
        grpMusteriSatislari.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMusteriSatislari).BeginInit();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(lblAra);
        pnlUst.Controls.Add(txtAra);
        pnlUst.Controls.Add(chkBorclu);
        pnlUst.Controls.Add(btnAra);
        pnlUst.Controls.Add(lblToplamBorc);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Location = new Point(0, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1140, 44);
        pnlUst.TabIndex = 0;
        //
        // lblAra
        //
        lblAra.AutoSize = true;
        lblAra.Location = new Point(8, 14);
        lblAra.Name = "lblAra";
        lblAra.Text = "Ara:";
        //
        // txtAra
        //
        txtAra.Location = new Point(42, 11);
        txtAra.Name = "txtAra";
        txtAra.PlaceholderText = "Ad, soyad veya telefon";
        txtAra.Size = new Size(220, 23);
        txtAra.TabIndex = 0;
        txtAra.KeyDown += txtAra_KeyDown;
        //
        // chkBorclu
        //
        chkBorclu.AutoSize = true;
        chkBorclu.Location = new Point(276, 13);
        chkBorclu.Name = "chkBorclu";
        chkBorclu.TabIndex = 1;
        chkBorclu.Text = "Yalnızca borçlu müşteriler";
        chkBorclu.UseVisualStyleBackColor = true;
        chkBorclu.CheckedChanged += chkBorclu_CheckedChanged;
        //
        // btnAra
        //
        btnAra.Location = new Point(456, 10);
        btnAra.Name = "btnAra";
        btnAra.Size = new Size(60, 26);
        btnAra.TabIndex = 2;
        btnAra.Text = "Ara";
        btnAra.UseVisualStyleBackColor = true;
        btnAra.Click += btnAra_Click;
        //
        // lblToplamBorc
        //
        lblToplamBorc.AutoSize = true;
        lblToplamBorc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblToplamBorc.Location = new Point(540, 14);
        lblToplamBorc.Name = "lblToplamBorc";
        lblToplamBorc.Text = "";
        //
        // grpMusteriler
        //
        grpMusteriler.Controls.Add(dgvMusteriler);
        grpMusteriler.Dock = DockStyle.Top;
        grpMusteriler.Location = new Point(0, 44);
        grpMusteriler.Name = "grpMusteriler";
        grpMusteriler.Padding = new Padding(6);
        grpMusteriler.Size = new Size(1140, 290);
        grpMusteriler.TabIndex = 1;
        grpMusteriler.TabStop = false;
        grpMusteriler.Text = "Müşteriler (borç, \"musteriBorcu\" fonksiyonu ile hesaplanır)";
        //
        // dgvMusteriler
        //
        dgvMusteriler.AllowUserToAddRows = false;
        dgvMusteriler.AllowUserToDeleteRows = false;
        dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMusteriler.BackgroundColor = SystemColors.Window;
        dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMusteriler.Dock = DockStyle.Fill;
        dgvMusteriler.Location = new Point(6, 22);
        dgvMusteriler.MultiSelect = false;
        dgvMusteriler.Name = "dgvMusteriler";
        dgvMusteriler.ReadOnly = true;
        dgvMusteriler.RowHeadersVisible = false;
        dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMusteriler.Size = new Size(1128, 262);
        dgvMusteriler.TabIndex = 0;
        dgvMusteriler.CellClick += dgvMusteriler_CellClick;
        dgvMusteriler.CellFormatting += dgvMusteriler_CellFormatting;
        dgvMusteriler.DataBindingComplete += dgvMusteriler_DataBindingComplete;
        //
        // grpMusteriSatislari
        //
        grpMusteriSatislari.Controls.Add(dgvMusteriSatislari);
        grpMusteriSatislari.Dock = DockStyle.Fill;
        grpMusteriSatislari.Location = new Point(0, 334);
        grpMusteriSatislari.Name = "grpMusteriSatislari";
        grpMusteriSatislari.Padding = new Padding(6);
        grpMusteriSatislari.Size = new Size(1140, 286);
        grpMusteriSatislari.TabIndex = 2;
        grpMusteriSatislari.TabStop = false;
        grpMusteriSatislari.Text = "Seçilen müşterinin satışları";
        //
        // dgvMusteriSatislari
        //
        dgvMusteriSatislari.AllowUserToAddRows = false;
        dgvMusteriSatislari.AllowUserToDeleteRows = false;
        dgvMusteriSatislari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMusteriSatislari.BackgroundColor = SystemColors.Window;
        dgvMusteriSatislari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMusteriSatislari.Dock = DockStyle.Fill;
        dgvMusteriSatislari.Location = new Point(6, 22);
        dgvMusteriSatislari.MultiSelect = false;
        dgvMusteriSatislari.Name = "dgvMusteriSatislari";
        dgvMusteriSatislari.ReadOnly = true;
        dgvMusteriSatislari.RowHeadersVisible = false;
        dgvMusteriSatislari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMusteriSatislari.Size = new Size(1128, 258);
        dgvMusteriSatislari.TabIndex = 0;
        dgvMusteriSatislari.DataBindingComplete += dgvMusteriSatislari_DataBindingComplete;
        //
        // MusterilerSekmesi
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(grpMusteriSatislari);
        Controls.Add(grpMusteriler);
        Controls.Add(pnlUst);
        Name = "MusterilerSekmesi";
        Size = new Size(1140, 620);
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        grpMusteriler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
        grpMusteriSatislari.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMusteriSatislari).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlUst;
    private Label lblAra;
    private TextBox txtAra;
    private CheckBox chkBorclu;
    private Button btnAra;
    private Label lblToplamBorc;
    private GroupBox grpMusteriler;
    private DataGridView dgvMusteriler;
    private GroupBox grpMusteriSatislari;
    private DataGridView dgvMusteriSatislari;
}
