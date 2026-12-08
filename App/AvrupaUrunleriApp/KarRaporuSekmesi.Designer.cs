namespace AvrupaUrunleriApp;

partial class KarRaporuSekmesi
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
        lblAciklama = new Label();
        lblOzet = new Label();
        dgvKar = new DataGridView();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKar).BeginInit();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(lblAciklama);
        pnlUst.Controls.Add(lblOzet);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Location = new Point(0, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1140, 84);
        pnlUst.TabIndex = 0;
        //
        // lblAciklama
        //
        lblAciklama.ForeColor = SystemColors.GrayText;
        lblAciklama.Location = new Point(8, 6);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(1100, 48);
        lblAciklama.Text = "Her ürün için \"urunKari\" fonksiyonu çağrılır. Maliyet; ürünün alış fiyatına, faturadaki " +
            "nakliye ve gümrük masraflarından düşen pay eklenerek bulunur ve fatura tarihindeki döviz kuru ile " +
            "ABD Doları'na (USD) çevrilir. Ürün birden fazla kez alındıysa alınan adetlere göre ortalama maliyet hesaplanır.";
        //
        // lblOzet
        //
        lblOzet.AutoSize = true;
        lblOzet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOzet.Location = new Point(8, 58);
        lblOzet.Name = "lblOzet";
        lblOzet.Text = "";
        //
        // dgvKar
        //
        dgvKar.AllowUserToAddRows = false;
        dgvKar.AllowUserToDeleteRows = false;
        dgvKar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvKar.BackgroundColor = SystemColors.Window;
        dgvKar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvKar.Dock = DockStyle.Fill;
        dgvKar.Location = new Point(0, 84);
        dgvKar.MultiSelect = false;
        dgvKar.Name = "dgvKar";
        dgvKar.ReadOnly = true;
        dgvKar.RowHeadersVisible = false;
        dgvKar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvKar.Size = new Size(1140, 536);
        dgvKar.TabIndex = 1;
        dgvKar.CellFormatting += dgvKar_CellFormatting;
        dgvKar.DataBindingComplete += dgvKar_DataBindingComplete;
        //
        // KarRaporuSekmesi
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(dgvKar);
        Controls.Add(pnlUst);
        Name = "KarRaporuSekmesi";
        Padding = new Padding(6, 0, 6, 6);
        Size = new Size(1140, 620);
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKar).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlUst;
    private Label lblAciklama;
    private Label lblOzet;
    private DataGridView dgvKar;
}
