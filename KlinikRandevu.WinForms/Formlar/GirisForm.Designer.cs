namespace KlinikRandevu.WinForms.Formlar;

partial class GirisForm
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
        tablo = new TableLayoutPanel();
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblAciklama = new DevExpress.XtraEditors.LabelControl();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblSifre = new DevExpress.XtraEditors.LabelControl();
        txtSifre = new DevExpress.XtraEditors.TextEdit();
        pnlButonlar = new FlowLayoutPanel();
        btnGiris = new DevExpress.XtraEditors.SimpleButton();
        btnHastaKaydi = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblBaslik, 0, 0);
        tablo.SetColumnSpan(lblBaslik, 2);
        tablo.Controls.Add(lblAciklama, 0, 1);
        tablo.SetColumnSpan(lblAciklama, 2);
        tablo.Controls.Add(lblKullaniciAdi, 0, 2);
        tablo.Controls.Add(txtKullaniciAdi, 1, 2);
        tablo.Controls.Add(lblSifre, 0, 3);
        tablo.Controls.Add(txtSifre, 1, 3);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 5;
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnGiris);
        pnlButonlar.Controls.Add(btnHastaKaydi);
        pnlButonlar.AutoSize = true;
        pnlButonlar.Dock = DockStyle.Bottom;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(13, 6, 13, 12);
        // 
        // lblBaslik
        // 
        lblBaslik.Appearance.Options.UseTextOptions = true;
        lblBaslik.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblBaslik.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblBaslik.Margin = new Padding(3, 4, 3, 4);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;
        lblBaslik.Text = "Giriş yap";
        // 
        // lblAciklama
        // 
        lblAciklama.Appearance.Options.UseTextOptions = true;
        lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblAciklama.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblAciklama.Margin = new Padding(3, 4, 3, 4);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Text = "Hastalar kullanıcı adı yerine TC kimlik numarasını yazar.";
        // 
        // lblKullaniciAdi
        // 
        lblKullaniciAdi.Anchor = AnchorStyles.Left;
        lblKullaniciAdi.Margin = new Padding(3, 3, 12, 3);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Text = "Kullanıcı adı";
        // 
        // txtKullaniciAdi
        // 
        txtKullaniciAdi.Dock = DockStyle.Fill;
        txtKullaniciAdi.Margin = new Padding(3, 4, 3, 4);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        // 
        // lblSifre
        // 
        lblSifre.Anchor = AnchorStyles.Left;
        lblSifre.Margin = new Padding(3, 3, 12, 3);
        lblSifre.Name = "lblSifre";
        lblSifre.Text = "Şifre";
        // 
        // txtSifre
        // 
        txtSifre.Dock = DockStyle.Fill;
        txtSifre.Margin = new Padding(3, 4, 3, 4);
        txtSifre.Name = "txtSifre";
        txtSifre.Properties.UseSystemPasswordChar = true;
        // 
        // btnGiris
        // 
        btnGiris.Margin = new Padding(3);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(100, 32);
        btnGiris.Text = "Giriş yap";
        btnGiris.Click += btnGiris_Click;
        // 
        // btnHastaKaydi
        // 
        btnHastaKaydi.Margin = new Padding(3);
        btnHastaKaydi.Name = "btnHastaKaydi";
        btnHastaKaydi.Size = new Size(180, 32);
        btnHastaKaydi.Text = "Hasta olarak kaydol";
        btnHastaKaydi.Click += btnHastaKaydi_Click;
        // 
        // GirisForm
        // 
        AcceptButton = btnGiris;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(440, 234);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "GirisForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Klinik Randevu Sistemi";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblBaslik;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnGiris;
    private DevExpress.XtraEditors.SimpleButton btnHastaKaydi;
}
