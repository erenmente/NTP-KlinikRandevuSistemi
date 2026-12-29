namespace KlinikRandevu.WinForms.Formlar;

partial class AnaForm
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

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        menu = new DevExpress.XtraBars.Navigation.AccordionControl();
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        lblSayfaBasligi = new DevExpress.XtraEditors.LabelControl();
        lblKisi = new DevExpress.XtraEditors.LabelControl();
        lblRol = new DevExpress.XtraEditors.LabelControl();
        btnAyarlar = new DevExpress.XtraEditors.SimpleButton();
        btnSifre = new DevExpress.XtraEditors.SimpleButton();
        btnCikis = new DevExpress.XtraEditors.SimpleButton();
        pnlSayfa = new DevExpress.XtraEditors.PanelControl();
        ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlSayfa).BeginInit();
        SuspendLayout();
        // 
        // menu
        // 
        menu.AllowItemSelection = true;
        menu.Dock = DockStyle.Left;
        menu.Name = "menu";
        menu.Size = new Size(230, 700);
        // 
        // pnlUst
        // 
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblSayfaBasligi);
        pnlUst.Controls.Add(lblKisi);
        pnlUst.Controls.Add(lblRol);
        pnlUst.Controls.Add(btnAyarlar);
        pnlUst.Controls.Add(btnSifre);
        pnlUst.Controls.Add(btnCikis);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(970, 64);
        // 
        // lblSayfaBasligi
        // 
        lblSayfaBasligi.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblSayfaBasligi.Appearance.Options.UseFont = true;
        lblSayfaBasligi.Location = new Point(16, 16);
        lblSayfaBasligi.Name = "lblSayfaBasligi";
        lblSayfaBasligi.Text = "Hoş geldiniz";
        // 
        // lblKisi
        // 
        lblKisi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblKisi.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblKisi.Appearance.Options.UseFont = true;
        lblKisi.Appearance.Options.UseTextOptions = true;
        lblKisi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblKisi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblKisi.Location = new Point(308, 12);
        lblKisi.Name = "lblKisi";
        lblKisi.Size = new Size(300, 20);
        // 
        // lblRol
        // 
        lblRol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblRol.Appearance.Options.UseTextOptions = true;
        lblRol.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblRol.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblRol.Location = new Point(308, 33);
        lblRol.Name = "lblRol";
        lblRol.Size = new Size(300, 20);
        // 
        // btnAyarlar
        // 
        btnAyarlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAyarlar.Location = new Point(622, 16);
        btnAyarlar.Name = "btnAyarlar";
        btnAyarlar.Size = new Size(96, 32);
        btnAyarlar.Text = "Ayarlar";
        btnAyarlar.Click += btnAyarlar_Click;
        // 
        // btnSifre
        // 
        btnSifre.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSifre.Location = new Point(728, 16);
        btnSifre.Name = "btnSifre";
        btnSifre.Size = new Size(120, 32);
        btnSifre.Text = "Şifre değiştir";
        btnSifre.Click += btnSifre_Click;
        // 
        // btnCikis
        // 
        btnCikis.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCikis.Location = new Point(858, 16);
        btnCikis.Name = "btnCikis";
        btnCikis.Size = new Size(96, 32);
        btnCikis.Text = "Çıkış yap";
        btnCikis.Click += btnCikis_Click;
        // 
        // pnlSayfa
        // 
        pnlSayfa.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlSayfa.Dock = DockStyle.Fill;
        pnlSayfa.Name = "pnlSayfa";
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1200, 700);
        Controls.Add(pnlSayfa);
        Controls.Add(pnlUst);
        Controls.Add(menu);
        MinimumSize = new Size(900, 560);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Klinik Randevu Sistemi";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)menu).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlSayfa).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraBars.Navigation.AccordionControl menu;
    private DevExpress.XtraEditors.PanelControl pnlUst;
    private DevExpress.XtraEditors.LabelControl lblSayfaBasligi;
    private DevExpress.XtraEditors.LabelControl lblKisi;
    private DevExpress.XtraEditors.LabelControl lblRol;
    private DevExpress.XtraEditors.SimpleButton btnAyarlar;
    private DevExpress.XtraEditors.SimpleButton btnSifre;
    private DevExpress.XtraEditors.SimpleButton btnCikis;
    private DevExpress.XtraEditors.PanelControl pnlSayfa;
}
