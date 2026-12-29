namespace KlinikRandevu.WinForms.Sayfalar;

partial class OzetSayfasi
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        tablo = new TableLayoutPanel();
        pnlHasta = new DevExpress.XtraEditors.PanelControl();
        lblHastaBaslik = new DevExpress.XtraEditors.LabelControl();
        lblHastaSayisi = new DevExpress.XtraEditors.LabelControl();
        pnlDoktor = new DevExpress.XtraEditors.PanelControl();
        lblDoktorBaslik = new DevExpress.XtraEditors.LabelControl();
        lblDoktorSayisi = new DevExpress.XtraEditors.LabelControl();
        pnlRandevu = new DevExpress.XtraEditors.PanelControl();
        lblRandevuBaslik = new DevExpress.XtraEditors.LabelControl();
        lblRandevuSayisi = new DevExpress.XtraEditors.LabelControl();
        pnlAcil = new DevExpress.XtraEditors.PanelControl();
        lblAcilBaslik = new DevExpress.XtraEditors.LabelControl();
        lblAcilSayisi = new DevExpress.XtraEditors.LabelControl();
        grafik = new DevExpress.XtraCharts.ChartControl();
        btnOrnekVeri = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHasta).BeginInit();
        pnlHasta.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlDoktor).BeginInit();
        pnlDoktor.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlRandevu).BeginInit();
        pnlRandevu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAcil).BeginInit();
        pnlAcil.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grafik).BeginInit();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 4;
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablo.Controls.Add(pnlHasta, 0, 0);
        tablo.Controls.Add(pnlDoktor, 1, 0);
        tablo.Controls.Add(pnlRandevu, 2, 0);
        tablo.Controls.Add(pnlAcil, 3, 0);
        tablo.Controls.Add(grafik, 0, 1);
        tablo.SetColumnSpan(grafik, 4);
        tablo.Controls.Add(btnOrnekVeri, 0, 2);
        tablo.SetColumnSpan(btnOrnekVeri, 4);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(10, 0, 10, 10);
        tablo.RowCount = 3;
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablo.RowStyles.Add(new RowStyle());
        // 
        // pnlHasta
        // 
        pnlHasta.Controls.Add(lblHastaBaslik);
        pnlHasta.Controls.Add(lblHastaSayisi);
        pnlHasta.Dock = DockStyle.Fill;
        pnlHasta.Margin = new Padding(6);
        pnlHasta.Name = "pnlHasta";
        // 
        // lblHastaBaslik
        // 
        lblHastaBaslik.Location = new Point(14, 12);
        lblHastaBaslik.Name = "lblHastaBaslik";
        lblHastaBaslik.Text = "Hastalar";
        // 
        // lblHastaSayisi
        // 
        lblHastaSayisi.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblHastaSayisi.Appearance.Options.UseFont = true;
        lblHastaSayisi.Location = new Point(14, 36);
        lblHastaSayisi.Name = "lblHastaSayisi";
        lblHastaSayisi.Text = "0";
        // 
        // pnlDoktor
        // 
        pnlDoktor.Controls.Add(lblDoktorBaslik);
        pnlDoktor.Controls.Add(lblDoktorSayisi);
        pnlDoktor.Dock = DockStyle.Fill;
        pnlDoktor.Margin = new Padding(6);
        pnlDoktor.Name = "pnlDoktor";
        // 
        // lblDoktorBaslik
        // 
        lblDoktorBaslik.Location = new Point(14, 12);
        lblDoktorBaslik.Name = "lblDoktorBaslik";
        lblDoktorBaslik.Text = "Doktorlar";
        // 
        // lblDoktorSayisi
        // 
        lblDoktorSayisi.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblDoktorSayisi.Appearance.Options.UseFont = true;
        lblDoktorSayisi.Location = new Point(14, 36);
        lblDoktorSayisi.Name = "lblDoktorSayisi";
        lblDoktorSayisi.Text = "0";
        // 
        // pnlRandevu
        // 
        pnlRandevu.Controls.Add(lblRandevuBaslik);
        pnlRandevu.Controls.Add(lblRandevuSayisi);
        pnlRandevu.Dock = DockStyle.Fill;
        pnlRandevu.Margin = new Padding(6);
        pnlRandevu.Name = "pnlRandevu";
        // 
        // lblRandevuBaslik
        // 
        lblRandevuBaslik.Location = new Point(14, 12);
        lblRandevuBaslik.Name = "lblRandevuBaslik";
        lblRandevuBaslik.Text = "Bugünkü randevular";
        // 
        // lblRandevuSayisi
        // 
        lblRandevuSayisi.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblRandevuSayisi.Appearance.Options.UseFont = true;
        lblRandevuSayisi.Location = new Point(14, 36);
        lblRandevuSayisi.Name = "lblRandevuSayisi";
        lblRandevuSayisi.Text = "0";
        // 
        // pnlAcil
        // 
        pnlAcil.Controls.Add(lblAcilBaslik);
        pnlAcil.Controls.Add(lblAcilSayisi);
        pnlAcil.Dock = DockStyle.Fill;
        pnlAcil.Margin = new Padding(6);
        pnlAcil.Name = "pnlAcil";
        // 
        // lblAcilBaslik
        // 
        lblAcilBaslik.Location = new Point(14, 12);
        lblAcilBaslik.Name = "lblAcilBaslik";
        lblAcilBaslik.Text = "Acil çıkanlar (son 30 gün)";
        // 
        // lblAcilSayisi
        // 
        lblAcilSayisi.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblAcilSayisi.Appearance.Options.UseFont = true;
        lblAcilSayisi.Location = new Point(14, 36);
        lblAcilSayisi.Name = "lblAcilSayisi";
        lblAcilSayisi.Text = "0";
        // 
        // grafik
        // 
        grafik.Dock = DockStyle.Fill;
        grafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        grafik.Margin = new Padding(6);
        grafik.Name = "grafik";
        // 
        // btnOrnekVeri
        // 
        btnOrnekVeri.AutoSize = true;
        btnOrnekVeri.Margin = new Padding(6);
        btnOrnekVeri.Name = "btnOrnekVeri";
        btnOrnekVeri.Padding = new Padding(12, 4, 12, 4);
        btnOrnekVeri.Text = "Örnek veri yükle";
        btnOrnekVeri.Click += btnOrnekVeri_Click;
        // 
        // OzetSayfasi
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(tablo);
        Name = "OzetSayfasi";
        Size = new Size(900, 560);
        tablo.ResumeLayout(false);
        tablo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlHasta).EndInit();
        pnlHasta.ResumeLayout(false);
        pnlHasta.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlDoktor).EndInit();
        pnlDoktor.ResumeLayout(false);
        pnlDoktor.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlRandevu).EndInit();
        pnlRandevu.ResumeLayout(false);
        pnlRandevu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAcil).EndInit();
        pnlAcil.ResumeLayout(false);
        pnlAcil.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grafik).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.PanelControl pnlHasta;
    private DevExpress.XtraEditors.LabelControl lblHastaBaslik;
    private DevExpress.XtraEditors.LabelControl lblHastaSayisi;
    private DevExpress.XtraEditors.PanelControl pnlDoktor;
    private DevExpress.XtraEditors.LabelControl lblDoktorBaslik;
    private DevExpress.XtraEditors.LabelControl lblDoktorSayisi;
    private DevExpress.XtraEditors.PanelControl pnlRandevu;
    private DevExpress.XtraEditors.LabelControl lblRandevuBaslik;
    private DevExpress.XtraEditors.LabelControl lblRandevuSayisi;
    private DevExpress.XtraEditors.PanelControl pnlAcil;
    private DevExpress.XtraEditors.LabelControl lblAcilBaslik;
    private DevExpress.XtraEditors.LabelControl lblAcilSayisi;
    private DevExpress.XtraCharts.ChartControl grafik;
    private DevExpress.XtraEditors.SimpleButton btnOrnekVeri;
}
