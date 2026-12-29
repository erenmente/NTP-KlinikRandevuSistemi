namespace KlinikRandevu.WinForms.Formlar;

partial class BaglantiAyarForm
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
        lblAciklama = new DevExpress.XtraEditors.LabelControl();
        lblSunucu = new DevExpress.XtraEditors.LabelControl();
        txtSunucu = new DevExpress.XtraEditors.TextEdit();
        lblPort = new DevExpress.XtraEditors.LabelControl();
        spnPort = new DevExpress.XtraEditors.SpinEdit();
        lblVeritabani = new DevExpress.XtraEditors.LabelControl();
        txtVeritabani = new DevExpress.XtraEditors.TextEdit();
        lblKullanici = new DevExpress.XtraEditors.LabelControl();
        txtKullanici = new DevExpress.XtraEditors.TextEdit();
        lblSifre = new DevExpress.XtraEditors.LabelControl();
        txtSifre = new DevExpress.XtraEditors.TextEdit();
        pnlButonlar = new FlowLayoutPanel();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtSunucu.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnPort.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtVeritabani.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblAciklama, 0, 0);
        tablo.SetColumnSpan(lblAciklama, 2);
        tablo.Controls.Add(lblSunucu, 0, 1);
        tablo.Controls.Add(txtSunucu, 1, 1);
        tablo.Controls.Add(lblPort, 0, 2);
        tablo.Controls.Add(spnPort, 1, 2);
        tablo.Controls.Add(lblVeritabani, 0, 3);
        tablo.Controls.Add(txtVeritabani, 1, 3);
        tablo.Controls.Add(lblKullanici, 0, 4);
        tablo.Controls.Add(txtKullanici, 1, 4);
        tablo.Controls.Add(lblSifre, 0, 5);
        tablo.Controls.Add(txtSifre, 1, 5);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 7;
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnVazgec);
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.AutoSize = true;
        pnlButonlar.Dock = DockStyle.Bottom;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(13, 6, 13, 12);
        // 
        // lblAciklama
        // 
        lblAciklama.Appearance.Options.UseTextOptions = true;
        lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblAciklama.Dock = DockStyle.Fill;
        lblAciklama.Margin = new Padding(3, 4, 3, 4);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Text = "PostgreSQL bağlantı bilgilerini girin. Bilgiler yalnızca bu bilgisayarda saklanır.";
        // 
        // lblSunucu
        // 
        lblSunucu.Anchor = AnchorStyles.Left;
        lblSunucu.Margin = new Padding(3, 3, 12, 3);
        lblSunucu.Name = "lblSunucu";
        lblSunucu.Text = "Sunucu";
        // 
        // txtSunucu
        // 
        txtSunucu.Dock = DockStyle.Fill;
        txtSunucu.Margin = new Padding(3, 4, 3, 4);
        txtSunucu.Name = "txtSunucu";
        // 
        // lblPort
        // 
        lblPort.Anchor = AnchorStyles.Left;
        lblPort.Margin = new Padding(3, 3, 12, 3);
        lblPort.Name = "lblPort";
        lblPort.Text = "Port";
        // 
        // spnPort
        // 
        spnPort.Dock = DockStyle.Fill;
        spnPort.Margin = new Padding(3, 4, 3, 4);
        spnPort.Name = "spnPort";
        spnPort.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spnPort.Properties.IsFloatValue = false;
        spnPort.Properties.MaxValue = new decimal(new int[] { 65535, 0, 0, 0 });
        spnPort.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblVeritabani
        // 
        lblVeritabani.Anchor = AnchorStyles.Left;
        lblVeritabani.Margin = new Padding(3, 3, 12, 3);
        lblVeritabani.Name = "lblVeritabani";
        lblVeritabani.Text = "Veritabanı";
        // 
        // txtVeritabani
        // 
        txtVeritabani.Dock = DockStyle.Fill;
        txtVeritabani.Margin = new Padding(3, 4, 3, 4);
        txtVeritabani.Name = "txtVeritabani";
        // 
        // lblKullanici
        // 
        lblKullanici.Anchor = AnchorStyles.Left;
        lblKullanici.Margin = new Padding(3, 3, 12, 3);
        lblKullanici.Name = "lblKullanici";
        lblKullanici.Text = "Kullanıcı adı";
        // 
        // txtKullanici
        // 
        txtKullanici.Dock = DockStyle.Fill;
        txtKullanici.Margin = new Padding(3, 4, 3, 4);
        txtKullanici.Name = "txtKullanici";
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
        // btnVazgec
        // 
        btnVazgec.Margin = new Padding(3);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(100, 32);
        btnVazgec.Text = "Vazgeç";
        btnVazgec.DialogResult = DialogResult.Cancel;
        // 
        // btnKaydet
        // 
        btnKaydet.Margin = new Padding(3);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(100, 32);
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // BaglantiAyarForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(480, 296);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "BaglantiAyarForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Bağlantı ayarları";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtSunucu.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnPort.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtVeritabani.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtKullanici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.LabelControl lblSunucu;
    private DevExpress.XtraEditors.TextEdit txtSunucu;
    private DevExpress.XtraEditors.LabelControl lblPort;
    private DevExpress.XtraEditors.SpinEdit spnPort;
    private DevExpress.XtraEditors.LabelControl lblVeritabani;
    private DevExpress.XtraEditors.TextEdit txtVeritabani;
    private DevExpress.XtraEditors.LabelControl lblKullanici;
    private DevExpress.XtraEditors.TextEdit txtKullanici;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
}
